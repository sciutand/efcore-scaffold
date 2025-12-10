## Set up

- run

```
dotnet user-secrets set ConnectionStrings:Default "Username=postgres;Password=postgres;Server=localhost;Database=idealy;port=5432"
```

- seed the database using Postgres/init-db.sql

- run ./generate-context.sh

## Problem

The context for the Class Bad and property foo is mossing the default value.

```csharp
entity.Property(e => e.Foo).HasColumnName("foo");
```
