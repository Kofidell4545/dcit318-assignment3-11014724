// DCIT 318 Assignment 3 - Question 3
// Warehouse Inventory Management System

using System;
using System.Collections.Generic;

namespace Question3
{
    // a. Marker interface
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }

    // b. Product classes
    public class ElectronicItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public string Brand { get; }
        public int WarrantyMonths { get; }
        public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
        {
            Id = id; Name = name; Quantity = quantity; Brand = brand; WarrantyMonths = warrantyMonths;
        }
        public override string ToString() => $"{Name} (Brand: {Brand}, Qty: {Quantity}, Warranty: {WarrantyMonths}m)";
    }

    public class GroceryItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }
        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id; Name = name; Quantity = quantity; ExpiryDate = expiryDate;
        }
        public override string ToString() => $"{Name} (Qty: {Quantity}, Expires: {ExpiryDate:yyyy-MM-dd})";
    }

    // e. Custom exceptions
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException(string msg) : base(msg) { }
    }
    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string msg) : base(msg) { }
    }
    public class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string msg) : base(msg) { }
    }

    // d. InventoryRepository
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private Dictionary<int, T> _items = new();
        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id))
                throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
            _items[item.Id] = item;
        }
        public T GetItemById(int id)
        {
            if (!_items.ContainsKey(id))
                throw new ItemNotFoundException($"Item with ID {id} not found.");
            return _items[id];
        }
        public void RemoveItem(int id)
        {
            if (!_items.Remove(id))
                throw new ItemNotFoundException($"Item with ID {id} not found.");
        }
        public List<T> GetAllItems() => new(_items.Values);
        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0)
                throw new InvalidQuantityException("Quantity cannot be negative.");
            var item = GetItemById(id);
            item.Quantity = newQuantity;
        }
    }

    // f. WareHouseManager
    public class WareHouseManager
    {
        private InventoryRepository<ElectronicItem> _electronics = new();
        private InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
            _electronics.AddItem(new ElectronicItem(2, "Smartphone", 20, "Samsung", 12));
            _groceries.AddItem(new GroceryItem(1, "Rice", 50, DateTime.Now.AddMonths(6)));
            _groceries.AddItem(new GroceryItem(2, "Milk", 30, DateTime.Now.AddDays(10)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
                Console.WriteLine(item);
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Stock increased for {item.Name}. New Qty: {item.Quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Item with ID {id} removed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public InventoryRepository<ElectronicItem> Electronics => _electronics;
        public InventoryRepository<GroceryItem> Groceries => _groceries;
    }

    public class Program
    {
        public static void Main()
        {
            var manager = new WareHouseManager();
            manager.SeedData();
            Console.WriteLine("Grocery Items:");
            manager.PrintAllItems(manager.Groceries);
            Console.WriteLine("\nElectronic Items:");
            manager.PrintAllItems(manager.Electronics);

            // Try duplicate
            try { manager.Electronics.AddItem(new ElectronicItem(1, "Tablet", 5, "Apple", 18)); }
            catch (Exception ex) { Console.WriteLine($"Duplicate: {ex.Message}"); }

            // Remove non-existent
            manager.RemoveItemById(manager.Groceries, 99);

            // Invalid quantity
            try { manager.Electronics.UpdateQuantity(1, -5); }
            catch (Exception ex) { Console.WriteLine($"InvalidQty: {ex.Message}"); }
        }
    }
}
