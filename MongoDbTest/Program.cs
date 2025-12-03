using MongoDB.Bson;
using MongoDB.Driver;
using MongoDbTest.Models;

namespace MongoDbTest
{


    internal class Program
    {
        static async Task Main(string[] args)
        {
            MongoService Ms = new MongoService();
            //var connectionString = "mongodb://localhost:27017"; 
            //var dbName = "PokemonMongoDb";
            //var pokemonCollectionName = "Pokemons";
            //var trainersCollectionName = "Trainers";
            //var client = new MongoClient(connectionString);
            //var db = client.GetDatabase(dbName);
            //var PokemonCollection = db.GetCollection<Pokemon>(pokemonCollectionName);
            //var TrainerCollection = db.GetCollection<Trainer>(trainersCollectionName);

            

            await Ms.Menu();

            //var Trainer = await TrainerCollection.Find(t => t.Name == "Brock").FirstOrDefaultAsync();
            //Trainer.Pokemons = await PokemonCollection.Find(p => p._Trainer.Id == Trainer.Id).ToListAsync();

            //var newTrainers = new List<Trainer>()
            //{
            //    new Trainer { Name = "Ash", Age = 10 },
            //    new Trainer { Name = "Misty", Age = 12 },
            //    new Trainer { Name = "Brock", Age = 15 }
            //};

            //var newPokemons = new List<Pokemon>()
            //{
            //    new Pokemon { Name = "Croagunk", Type = "Water", Level = 3, _Trainer = newTrainers[2] },
            //    new Pokemon { Name = "Snubbul", Type = "Fairy", Level = 100, _Trainer = newTrainers[1]  },
            //};

            //await collection.InsertManyAsync(newPokemons);
            //await collection.InsertManyAsync(newTrainers);

            //var Results = await collection.FindAsync(_ => true);
            //foreach(var p in Results.ToList())
            //{
            //    Console.WriteLine($"{p.Id} {p.Name}");
            //}

        }
    }
}
