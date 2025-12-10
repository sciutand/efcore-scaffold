## Set up

- run

```
dotnet user-secrets  --project Postgres set ConnectionStrings:Default "your-connection-string"
```

- seed the database using Postgres/init-db.sql

- run ./generate-context.sh

## Problem

The context for the Class Bad and property foo is mossing the default value.

```csharp
entity.Property(e => e.Foo).HasColumnName("foo");
```
