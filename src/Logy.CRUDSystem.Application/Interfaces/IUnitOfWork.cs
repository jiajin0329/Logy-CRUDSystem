namespace Logy.CRUDSystem.Application.Interfaces;

/// <summary>將本次工作範圍內登記的異動一併寫入資料庫。</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
