# Database Optimization Guide

## Indexing

### Primary Keys
Every table must have a primary key:
```sql
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);
```

### Foreign Keys
Create indexes on foreign key columns for join performance.

### Search Columns
Index frequently searched columns:
```sql
CREATE INDEX IX_Users_Name ON Users(Name);
CREATE INDEX IX_Users_Email ON Users(Email);
```

## Query Optimization

### Use Specific Columns
```sql
-- GOOD
SELECT UserId, Name FROM Users;

-- BAD
SELECT * FROM Users;
```

### Add WHERE Clauses
```csharp
// GOOD - Filter in database
var users = context.Users.Where(u => u.Active).ToList();

// BAD - Filter in memory
var users = context.Users.ToList().Where(u => u.Active).ToList();
```

### Use Joins
```csharp
// GOOD - Single query
var data = context.Users
    .Include(u => u.Orders)
    .ToList();

// BAD - Multiple queries
var users = context.Users.ToList();
foreach (var user in users)
{
    var orders = context.Orders.Where(o => o.UserId == user.Id).ToList();
}
```

## Entity Framework Best Practices

- Use `AsNoTracking()` for read-only queries
- Use pagination for large result sets
- Implement lazy loading carefully
- Consider caching for frequently accessed data

---

**Last Updated**: 2026-12-23
