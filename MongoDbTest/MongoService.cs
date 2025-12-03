using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Driver;
using MongoDbTest.Models;

namespace MongoDbTest
{
    public class MongoService
    {
        string ConnectionString = "mongodb://localhost:27017";
        string DatabaseName = "PokemonMongoDb"; 
        string PokemonCollection = "Pokemons";
        string TrainerCollection = "Trainers";

        private IMongoCollection<T> ConnectToMongo<T>(in string collection)
        {
            var client = new MongoClient(ConnectionString);
            var db = client.GetDatabase(DatabaseName);

            return db.GetCollection<T>(collection);
        }

        private async Task<List<Pokemon>> GetAllPokemons()
        {
            var AllPokemons = ConnectToMongo<Pokemon>(PokemonCollection);
            var Result = await AllPokemons.FindAsync(_ => true);

            return Result.ToList();
        }

       

        public async Task UpdatePokemonOwner()
        {
            var AllPokemons = ConnectToMongo<Pokemon>(PokemonCollection);
            var AllTrainers = ConnectToMongo<Trainer>(TrainerCollection);
            Trainer t = await AllTrainers.Find(trainer => trainer.Name == "Ash").FirstOrDefaultAsync();
            var WildPokemons = await AllPokemons.FindAsync(p => p._Trainer == null);
            if(WildPokemons == null)
            {
                return;
            }
            foreach(var WP in WildPokemons.ToList())
            {
                var Filter = Builders<Pokemon>.Filter.Eq(p => p.Id, WP.Id);

                var Update = Builders<Pokemon>.Update.Set(p => p._Trainer, t);

                await AllPokemons.UpdateOneAsync(Filter, Update);

            }
        }

        public async Task UpdateTrainersPokemon()
        {
            await UpdatePokemonOwner();
            var AllPokemons = ConnectToMongo<Pokemon>(PokemonCollection);
            var AllTrainers = ConnectToMongo<Trainer>(TrainerCollection);
            var nullPokemons = await AllTrainers.FindAsync(trainer => trainer.Pokemons.Count == 0);
            foreach(var trainer in nullPokemons.ToList())
            {
                var SearchPokemons = await AllPokemons.FindAsync(p => p._Trainer.Id == trainer.Id);
                foreach(var pokemon in SearchPokemons.ToList())
                {
                    var Filter = Builders<Trainer>.Filter.Eq(t => t.Id, trainer.Id);
                    var Update = Builders<Trainer>.Update.Push(t => t.Pokemons, pokemon);
                    await AllTrainers.UpdateOneAsync(Filter, Update);

                }
            }
        }




        private async Task<List<Trainer>> GetAllTrainers()
        {
            var AllTrainers =  ConnectToMongo<Trainer>(TrainerCollection);
            var Result = await AllTrainers.FindAsync(_ => true);

            return Result.ToList();
        }

        private async Task<Trainer> GetSpecificTrainer(string name)
        {
            var AllTrainers = ConnectToMongo<Trainer>(TrainerCollection);
            Trainer trainer = await AllTrainers.Find(t => t.Name == name).FirstOrDefaultAsync();
            return trainer;
        }



        private async Task<List<Pokemon>> GetPokemonsWithTrainer(Trainer t)
        {
            var AllPokemons = ConnectToMongo<Pokemon>(PokemonCollection);
            var TrainersPokemon = await AllPokemons.FindAsync(p => p._Trainer.Id == t.Id);
            return TrainersPokemon.ToList();

        }


        private async Task<List<Pokemon>> GetPokemonsWithTrainerName(string name)
        {
            var AllTrainers = ConnectToMongo<Trainer>(TrainerCollection);
            Trainer trainer = await AllTrainers.Find(t => t.Name == name).FirstOrDefaultAsync();


            var AllPokemons = ConnectToMongo<Pokemon>(PokemonCollection);
            var TrainersPokemon = await AllPokemons.FindAsync(p => p._Trainer.Id == trainer.Id);
            return TrainersPokemon.ToList();

        }

        private async Task<List<Pokemon>> GetPokemonsWithTrainerEasy(Trainer t)
        {
            return t.Pokemons.ToList();

        }




        public async Task Menu()
        {
            List<string> options = ["List all Pokemons", "List all trainers", "Select trainer", "Get pokemons by their trainers name", "Get trainers Pokemons", ""];
            string prompt = "What do you want to do?";
            FunMenu ServiceMenu = new(options, prompt);
            ServiceMenu.Run();
            
            switch(ServiceMenu.SelectedIndex)
            {
                case 0:
                    var AllPokemons = await GetAllPokemons();
                    foreach(var p in AllPokemons)
                    {
                        if(p._Trainer == null)
                        {
                            Console.WriteLine(p.Name + " " + p.Level);
                        }
                        else
                        {

                            Console.WriteLine(p.Name + " " + p.Level + " " + p._Trainer.Name);
                        }
                    }
                    break;

                case 1:
                    var AllTrainers = await GetAllTrainers();
                    foreach(var t in AllTrainers)
                    {
                        Console.WriteLine(t.Name + " " + t.Id);
                        foreach(Pokemon p in t.Pokemons)
                        {
                            Console.WriteLine($"\t-{p.Name}");
                        }
                        Console.WriteLine("------------\n");
                    }
                    break;

                case 2:
                    List<string> _options = new();
                    var Trainers = await GetAllTrainers();
                    foreach(var trainer in Trainers)
                    {
                        _options.Add(trainer.Name);
                    }
                    string _prompt = "Choose trainer";
                    FunMenu TrainerMenu = new(_options, _prompt);
                    TrainerMenu.Run();

                    Trainer SelectedTrainer = Trainers[TrainerMenu.SelectedIndex];
                    Console.WriteLine($"You selected {SelectedTrainer.Name} ID: {SelectedTrainer.Id}");
                    break;

                case 3:
                   
                    break;
            }
        }


    }
}
