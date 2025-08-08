// DCIT 318 Assignment 3 - Question 2
// Healthcare System with Generics and Collections

using System;
using System.Collections.Generic;
using System.Linq;

namespace Question2
{
    // a. Generic Repository
    public class Repository<T>
    {
        private List<T> items = new();
        public void Add(T item) => items.Add(item);
        public List<T> GetAll() => new(items);
        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
        public bool Remove(Func<T, bool> predicate)
        {
            var item = items.FirstOrDefault(predicate);
            if (item != null)
                return items.Remove(item);
            return false;
        }
    }

    // b. Patient
    public class Patient
    {
        public int Id;
        public string Name;
        public int Age;
        public string Gender;
        public Patient(int id, string name, int age, string gender)
        {
            Id = id; Name = name; Age = age; Gender = gender;
        }
        public override string ToString() => $"{Id}: {Name}, {Age} yrs, {Gender}";
    }

    // c. Prescription
    public class Prescription
    {
        public int Id;
        public int PatientId;
        public string MedicationName;
        public DateTime DateIssued;
        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id; PatientId = patientId; MedicationName = medicationName; DateIssued = dateIssued;
        }
        public override string ToString() => $"{MedicationName} (Issued: {DateIssued:yyyy-MM-dd})";
    }

    // g. HealthSystemApp
    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new();
        private Repository<Prescription> _prescriptionRepo = new();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Alice Smith", 30, "F"));
            _patientRepo.Add(new Patient(2, "Bob Jones", 45, "M"));
            _patientRepo.Add(new Patient(3, "Carol Lee", 28, "F"));

            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Now.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Cetirizine", DateTime.Now.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(5, 2, "Metformin", DateTime.Now));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap = _prescriptionRepo.GetAll()
                .GroupBy(p => p.PatientId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public void PrintAllPatients()
        {
            foreach (var p in _patientRepo.GetAll())
                Console.WriteLine(p);
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list) ? list : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            var prescriptions = GetPrescriptionsByPatientId(id);
            if (prescriptions.Count == 0)
                Console.WriteLine("No prescriptions found.");
            else
                foreach (var p in prescriptions)
                    Console.WriteLine(p);
        }
    }

    public class Program
    {
        public static void Main()
        {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            Console.WriteLine("All Patients:");
            app.PrintAllPatients();
            Console.WriteLine("\nPrescriptions for Patient ID 1:");
            app.PrintPrescriptionsForPatient(1);
        }
    }
}
