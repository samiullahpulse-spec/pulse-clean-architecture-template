namespace MyProject.Application.Common.Interfaces;

/// <summary>
/// Marker for commands whose handler must run inside a single database transaction
/// (see <c>TransactionBehavior</c>). Only add it when a handler saves more than once.
/// </summary>
public interface ITransactionalRequest;
