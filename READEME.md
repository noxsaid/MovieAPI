# MovieApiSolution

## Database setup

Requires the .NET 10 SDK and Docker. Run the commands from the repository root in bash or zsh.
Replace `<your password>` with your own password (avoid `;`, `$` and quotes).
Port 3306 must be free.

1. Start MySQL:

   ```bash
   docker run -d --name movieapi-mysql \
     -e MYSQL_ROOT_PASSWORD='<your password>' \
     -e MYSQL_DATABASE=movie_api \
     -p 127.0.0.1:3306:3306 \
     mysql:8.4
   ```

2. Wait until MySQL is ready, then create the tables and sample data (only needed once):

   ```bash
   until docker exec movieapi-mysql mysqladmin ping -h 127.0.0.1 --silent; do sleep 2; done

   docker exec -i movieapi-mysql \
     sh -c 'mysql -uroot -p"$MYSQL_ROOT_PASSWORD" movie_api' < .github/database/init.sql
   ```

3. Give the API its connection string:

   ```bash
   dotnet user-secrets set "ConnectionStrings:MovieDb" \
     "Server=localhost;Port=3306;Database=movie_api;User ID=root;Password=<your password>;" \
     --project MovieApi
   ```

4. Start the API:

   ```bash
   dotnet run --project MovieApi
   ```

   Open `/api/health/db` on the address it prints to check the database connection.

Next time, start the existing database with `docker start movieapi-mysql`.

User secrets are only read in the `Development` environment. Elsewhere, set the
`ConnectionStrings__MovieDb` environment variable.