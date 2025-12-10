 dotnet ef dbcontext scaffold "Name=ConnectionStrings:Default" Npgsql.EntityFrameworkCore.PostgreSQL \
-c AppDbContext \
--project Postgres \
-f \
--namespace Postgres.Data \
-o ./Postgres/Data