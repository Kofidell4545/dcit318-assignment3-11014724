// DCIT 318 Assignment 3 - Question 5
// Inventory System with Records, Generics, and File I/O

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Question5
{
    // a. InventoryItem record
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    // b. Marker interface
    public interface IInventoryEntity
    {
        int Id { get; }
    }

    // c. InventoryLogger
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private List<T> _log = new();
        private string _filePath;
        public InventoryLogger(string filePath) { _filePath = filePath; }
        public void Add(T item) => _log.Add(item);
        public List<T> GetAll() => new(_log);
        public void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(_log);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Save error: {ex.Message}");
            }
        }
        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath)) return;
                var json = File.ReadAllText(_filePath);
                var items = JsonSerializer.Deserialize<List<T>>(json);
                if (items != null) _log = items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Load error: {ex.Message}");
            }
        }
    }

    // f. InventoryApp
    public class InventoryApp
    {
        private InventoryLogger<InventoryItem> _logger = new("inventory.json");
        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Pen", 100, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Notebook", 50, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Stapler", 20, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Marker", 30, DateTime.Now));
            _logger.Add(new InventoryItem(5, "Folder", 10, DateTime.Now));
        }
        public void SaveData() => _logger.SaveToFile();
        public void LoadData() => _logger.LoadFromFile();
        public void PrintAllItems()
        {
            foreach (var item in _logger.GetAll())
                Console.WriteLine($"{item.Name} (ID: {item.Id}, Qty: {item.Quantity}, Added: {item.DateAdded:yyyy-MM-dd})");
        }
    }

    public class Program
    {
        public static void Main()
        {
            var app = new InventoryApp();
            app.SeedSampleData();
            app.SaveData();
            // Simulate new session
            app = new InventoryApp();
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
