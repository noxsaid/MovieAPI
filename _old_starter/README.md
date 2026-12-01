## Setup

1. Skapa en MySQL databas "**movie_api**".
2. I mappen **Database** hittar du **script.sql**, där hittar du queris för att skapa tabellen **movies** och även "INSERT INTO"-queries för att slänga in data i tabellen efteråt.
3. Gå sedan in i filen **Repositories/MovieRepository.cs**, på rad 13 hittar du:
    ```c#
        _connectionString = "Server=localhost;Port=3306;Database=movie_api;User ID=root;Password=kurslosenord;";
    ```
   Ändra den så den matchar dina inställningar.
4. Starta programmet i terminalen med "dotnet run" och gå sen till -> **http://localhost:5092/api/movies**
5. Om allt funkar ska du sen en JSON-fil med filmerna som finns i databasen.
