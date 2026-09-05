using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Persistence.Abstractions;
using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace LoyaltyNet.Infrastructure.Persistence;

/// <summary>
/// 
/// </summary>
/// <param name="connection"></param>
/// <param name="logger"></param>
internal sealed class DbTransactionManager(DbConnection connection, ILogger<DbTransactionManager> logger)
    : IDbTransactionExecutor, IDbTransactionListener, IEFCoreContextEnlistment
{
    private readonly List<EFCoreContext> _contexts = [];
    private DbTransaction? _currentTransaction;

    /// <inheritdoc/>
    public Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        => ExecuteInTransactionAsync(action, IsolationLevel.ReadCommitted, cancellationToken);

    /// <inheritdoc/>
    public Task ExecuteInTransactionAsync(
        Func<Task> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        return ExecuteInTransactionAsync<object?>(async () =>
        {
            await action();
            return null;
        }, isolationLevel, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, CancellationToken cancellationToken = default)
        => ExecuteInTransactionAsync(action, IsolationLevel.ReadCommitted, cancellationToken);

    /// <inheritdoc/>
    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (_currentTransaction is { } existingTransaction)
        {
            if (isolationLevel != IsolationLevel.Unspecified &&
                existingTransaction.IsolationLevel != isolationLevel)
            {
                throw new InvalidOperationException(
                    $"Cannot execute action with isolation level '{isolationLevel}' inside an active transaction with '{existingTransaction.IsolationLevel}'.");
            }

            return await action();
        }

        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var transaction = await connection.BeginTransactionAsync(isolationLevel, cancellationToken);
        SetCurrentTransaction(transaction);

        try
        {
            var result = await action();
            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Transaction execution failed and will be rolled back.");
            throw;
        }
        finally
        {
            SetCurrentTransaction(null);
        }
    }

    /// <inheritdoc/>
    public void Enlist(EFCoreContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!_contexts.Contains(context))
        {
            _contexts.Add(context);

            if (_currentTransaction is not null)
            {
                ApplyTransaction(context, _currentTransaction);
            }
        }
    }

    /// <inheritdoc/>
    public void OnTransactionStarted(DbTransaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (_currentTransaction is not null && _currentTransaction != transaction)
        {
            throw new InvalidOperationException(
                "A new database transaction was started while another transaction is already active in the current scope.");
        }

        SetCurrentTransaction(transaction);
    }

    /// <inheritdoc/>
    public void OnTransactionCompleted(DbTransaction transaction)
    {
        if (_currentTransaction == transaction)
        {
            SetCurrentTransaction(null);
        }
    }

    private void SetCurrentTransaction(DbTransaction? transaction)
    {
        if (_currentTransaction == transaction)
        {
            return;
        }

        _currentTransaction = transaction;

        foreach (var context in _contexts)
        {
            ApplyTransaction(context, _currentTransaction);
        }
    }

    private static void ApplyTransaction(EFCoreContext context, DbTransaction? transaction)
    {
        if (context.Database.CurrentTransaction?.GetDbTransaction() != transaction)
        {
            context.Database.UseTransaction(transaction);
        }
    }
}
