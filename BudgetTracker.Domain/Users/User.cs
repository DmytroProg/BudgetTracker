using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Users.Events;

namespace BudgetTracker.Domain.Users;

public sealed class User : Entity
{
    public User(Guid id,
                FirstName firstName,
                LastName lastName,
                Email email, 
                Icon? icon) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UserIcon = icon;
    }
    
    private User() {}
    
    public FirstName FirstName { get; private set; }
    public LastName LastName { get; private set; }
    public Email Email { get; private set; }
    public Icon? UserIcon { get; private set; }

    public static User Create(FirstName firstName,
                       LastName lastName,
                       Email email,
                       Icon? icon)
    {
        var user = new User(Guid.NewGuid(),
                            firstName,
                            lastName,
                            email,
                            icon);

        user.RaiseDomainEvent(new UserCreatedDomainEvent(user.Id));
        
        return user;
    }
}