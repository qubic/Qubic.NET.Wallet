using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Qubic.Services;
using Qubic.Services.Storage;

namespace Qubic.Net.Wallet.Services;

/// <summary>
/// Repairs tracked-transaction rows that the tracker gave up on as "Unknown".
///
/// TransactionTrackerService only ever re-checks Pending transactions, so once a
/// transaction is marked Unknown it stays that way — even when the wallet's own
/// history sync later records the very same transaction with its outcome. That left
/// rows showing "Unknown" in Tracked while the same hash appears as a normal
/// (included) transaction in All Transactions.
///
/// While the wallet DB is open, this reconciler periodically looks for Unknown
/// tracked transactions whose hash exists in the synced `transactions` table. A row
/// there proves the transaction was included in a tick; the recorded
/// money_flew/success verdict (when present) decides Confirmed vs Failed, and
/// inclusion without a recorded verdict counts as Confirmed. The repaired status is
/// written back through the tracker, so every page (History, Home, progress dialog)
/// sees it and the tracker keeps treating it as resolved.
/// </summary>
public sealed class TrackedTxReconciler(
    WalletStorageService storage,
    TransactionTrackerService tracker) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    /// <summary>Raised after a pass repaired one or more tracked rows, with the number repaired.</summary>
    public event Action<int>? OnReconciled;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (!stoppingToken.IsCancellationRequested
               && await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
        {
            try
            {
                ReconcileOnce();
            }
            catch
            {
                // Never let the reconciler take the app down; retry next tick.
            }
        }
    }

    /// <summary>One reconcile pass over the currently open wallet DB. Returns the number of repaired rows.</summary>
    public int ReconcileOnce()
    {
        if (!storage.IsOpen)
            return 0;

        var repaired = ReconcilePass(storage.Database, tracker);
        if (repaired > 0)
            OnReconciled?.Invoke(repaired);
        return repaired;
    }

    /// <summary>
    /// Core pass, separable for testing: flip Unknown tracked rows to
    /// Confirmed/Failed when the synced history proves the outcome. Never touches
    /// Pending rows (the tracker owns those) or non-Unknown resolutions (no
    /// downgrades of Confirmed/Failed).
    /// </summary>
    public static int ReconcilePass(WalletDatabase db, TransactionTrackerService tracker)
    {
        var repaired = 0;
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var tx in tracker.Transactions)
        {
            if (tx.Status != TrackedTxStatus.Unknown || !seen.Add(tx.Hash))
                continue;

            var stored = db.GetTransactionByHash(tx.Hash);
            if (stored == null)
                continue; // not synced (yet) — nothing to reconcile against

            var verdict = stored.MoneyFlew ?? stored.Success;
            var isZeroAmountContractCall = tx.Amount == 0 && tx.InputType > 0;

            // Included in a tick. With a recorded verdict that verdict decides;
            // without one, inclusion itself is the confirmation.
            var moneyFlew = verdict ?? true;
            tx.MoneyFlew = moneyFlew;
            tx.Status = moneyFlew || isZeroAmountContractCall
                ? TrackedTxStatus.Confirmed
                : TrackedTxStatus.Failed;
            tx.ResolvedUtc ??= DateTime.UtcNow;

            db.UpsertTrackedTransaction(tx);
            repaired++;
        }

        return repaired;
    }
}
