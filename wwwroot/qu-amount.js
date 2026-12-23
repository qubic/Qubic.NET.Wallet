// Live thousand separators for QU amount boxes (Components/Shared/QuAmountInput.razor).
//
// While the user types or deletes, the box keeps only digits, grouped in threes ("1,250,000"), and
// the caret stays where the typing is: it is placed by counting digits, not characters, so a
// separator appearing or disappearing under the caret never moves it. A letter never makes it into
// the box, and deleting the separator in front of the caret takes the digit before it instead of
// putting the separator straight back.
//
// The amount itself is decided on the server, which receives the input event carrying the grouped
// text. The script's other job is to stop Blazor's re-render from fighting the keyboard: the box is
// re-rendered from the amount after every keystroke, and writing that value back would move the
// caret to the end ("1,25|0" -> "1,250|") or undo a keystroke still in flight (the echo of the one
// before).
//
// Paste, drop and undo are left to the server's parser, which is more liberal than a digits-only
// mask: "1.250.000", "1 250 000" and a pasted "1,250,000.00" all read as 1250000 there, whereas
// grouping their digits would give 1250000000. The box is then re-rendered from the amount.
window.qbQuAmount = (() => {
    const valueProp = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value');
    const digitsOf = (s) => s.replace(/[^0-9]/g, '');

    // "01250000" -> "1,250,000"; a lone "0" stays "0".
    function group(digits) {
        return digits.replace(/^0+(?=\d)/, '').replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }

    // Where the caret goes to sit just after the `count`-th digit of `text` (or at its end).
    function afterDigit(text, count) {
        if (count <= 0) return 0;
        let seen = 0;
        for (let i = 0; i < text.length; i++) {
            if (text[i] >= '0' && text[i] <= '9' && ++seen === count) return i + 1;
        }
        return text.length;
    }

    // Writes the text without going through the guarded `value` setter below, and notes it as
    // rendered so a later echo of it can be recognised.
    function put(el, text) {
        if (valueProp.get.call(el) !== text) valueProp.set.call(el, text);
        remember(el, text);
    }

    function remember(el, text) {
        const seen = el._qbQuSeen;
        if (seen.size > 64) seen.clear();
        seen.add(text);
    }

    function onInput(e) {
        const el = e.currentTarget;
        const isTyping = !e.inputType || /^(insertText|delete)/.test(e.inputType);
        // Paste, drop, undo: the server's parser reads the text as it came in.
        if (!isTyping) return;

        const raw = el.value;
        const caret = el.selectionStart ?? raw.length;
        let digits = digitsOf(raw);
        let digitsBefore = digitsOf(raw.slice(0, caret)).length;

        // Nothing but a separator went: take the digit next to the caret instead, so backspace
        // after a comma removes a digit rather than putting the comma straight back.
        if (group(digits) === el._qbQuShown) {
            if (e.inputType === 'deleteContentBackward' && digitsBefore > 0) {
                digits = digits.slice(0, digitsBefore - 1) + digits.slice(digitsBefore);
                digitsBefore--;
            } else if (e.inputType === 'deleteContentForward' && digitsBefore < digits.length) {
                digits = digits.slice(0, digitsBefore) + digits.slice(digitsBefore + 1);
            }
        }

        const text = group(digits);
        el._qbQuShown = text;
        put(el, text);
        if (el.ownerDocument.activeElement === el) {
            const pos = afterDigit(text, digitsBefore);
            try { el.setSelectionRange(pos, pos); } catch { /* not a text control */ }
        }
    }

    // Puts `text` (the amount as the server holds it) in the box, replacing `expected` — what the
    // box held when the server read it. If the box has moved on since (more typing is in flight),
    // the newer keystroke wins and its own reply settles the box.
    function sync(el, expected, text) {
        if (el.value !== expected) return;
        el._qbQuShown = text;
        put(el, text);
        if (el.ownerDocument.activeElement === el) {
            try { el.setSelectionRange(text.length, text.length); } catch { /* not a text control */ }
        }
    }

    function attach(el) {
        if (!el || el._qbQuAttached) return;
        el._qbQuAttached = true;
        el._qbQuSeen = new Set([el.value]);
        el._qbQuShown = el.value;

        // Blazor assigns `el.value` after every render, and a plain assignment puts the caret at
        // the end. Skip a write that leaves the box as it is, and while the box has focus skip a
        // write of text that was already rendered before: that is the echo of an earlier keystroke,
        // and applying it would undo typing still in flight. The echo of the latest keystroke
        // leaves the box unchanged; a write of text never seen before (another part of the page
        // setting the amount, or a script filling the field) goes through.
        Object.defineProperty(el, 'value', {
            configurable: true,
            get() { return valueProp.get.call(this); },
            set(v) {
                if (v === valueProp.get.call(this)) { remember(this, v); return; }
                const focused = this.ownerDocument.activeElement === this;
                if (focused && this._qbQuSeen.has(v)) return;
                valueProp.set.call(this, v);
                remember(this, v);
                this._qbQuShown = v;
            }
        });

        el.addEventListener('input', onInput);
    }

    return { attach, sync };
})();
