using BudgetTracker.Application.Exceptions;
using BudgetTracker.Domain.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Infrastructure;

public class BudgetTrackerContext : DbContext, IUnitOfWork, IDbSetProvider
{
    private readonly IPublisher _publisher;
    
    public BudgetTrackerContext(DbContextOptions<BudgetTrackerContext> options, 
                                IPublisher publisher) : base(options)
    {
        _publisher = publisher;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BudgetTrackerContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        try
        {
            var result = await base.SaveChangesAsync(cancellationToken);

            await PublishDomainEventsAsync();

            return result;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("Concurrency exception occured", ex);
        }
    }
    
    public IQueryable<T> GetAll<T>() where T : class
        => Set<T>().AsNoTrackingWithIdentityResolution();

    private async Task PublishDomainEventsAsync()
    {
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                var domainEvents = entity.GetDomainEvents();
                
                entity.ClearDomainEvents();

                return domainEvents;
            })
            .ToArray();

        foreach (var domainEvent in domainEvents)
        {
            await _publisher.Publish(domainEvent);
        }
    }

}