using System;
using System.IO;
using System.Runtime.Serialization.Json;
using TaskFlow.Models;

namespace TaskFlow.Services
{
    public class BoardPersistenceService
    {
        private readonly string _filePath;

        public BoardPersistenceService()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "TaskFlow");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            _filePath = Path.Combine(folder, "board.json");
        }

        public void Save(BoardState state)
        {
            using (FileStream stream = new FileStream(_filePath, FileMode.Create))
            {
                var serializer = new DataContractJsonSerializer(typeof(BoardState));
                serializer.WriteObject(stream, state);
            }
        }

        public BoardState Load()
        {
            if (!File.Exists(_filePath))
                return new BoardState();

            using (FileStream stream = new FileStream(_filePath, FileMode.Open))
            {
                var serializer = new DataContractJsonSerializer(typeof(BoardState));
                return serializer.ReadObject(stream) as BoardState ?? new BoardState();
            }
        }
    }
}
