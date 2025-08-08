using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using CargoMate.Models;

namespace CargoMate.Services
{
    public class DatabaseService
    {
        readonly SQLiteAsyncConnection _database;
            
        public DatabaseService(String dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Vehicle>().Wait();
            _database.CreateTableAsync<Driver>().Wait();
            _database.CreateTableAsync<Trip>().Wait();
            _database.CreateTableAsync<Payment>().Wait();
            _database.CreateTableAsync<Expense>().Wait();

        }

        public Task<List<Vehicle>> GetVehiclesAsync()
        {
            return _database.Table<Vehicle>().ToListAsync();
        }
        public Task<int>SaveVehicleAsync(Vehicle vehicle)
        {
            if (vehicle.Id != 0)
                return _database.UpdateAsync(vehicle);
            else
                return _database.InsertAsync(vehicle);
        }
        public Task<int> DeleteVehicleAsync(Vehicle vehicle)
        {
            return _database.DeleteAsync(vehicle);
        }
        public Task<List<Driver>> GetDriverAsync()
        {
            return _database.Table<Driver>().ToListAsync();
        }
        public Task<int> SaveDriverAsync(Driver driver)
        {
            if (driver.Id != 0)
                return _database.UpdateAsync(driver);
            else
                return _database.InsertAsync(driver);
        }
        public Task<int> DeleteDriverAsync(Driver driver)
        {
            return _database.DeleteAsync(driver);
        }
        public Task<List<Trip>> GetTripAsync()
        {
            return _database.Table<Trip>().ToListAsync();
        }
        public Task<int> SaveTripAsync(Trip trip)
        {
            if (trip.Id != 0)
                return _database.UpdateAsync(trip);
            else
                return _database.InsertAsync(trip);
        }
        public Task<int> DeleteTripAsync(Trip trip)
        {
            return _database.DeleteAsync(trip);
        }
        public Task<int> ExecuteAsync(string query, params object[] args)
        {
            return _database.ExecuteAsync(query, args);
        }

        public Task<CreateTableResult> CreateTableAsync<T>() where T : new()
        {
            return _database.CreateTableAsync<T>();
        }
        public Task<List<Payment>> GetPaymentsAsync()
        {
            return _database.Table<Payment>().OrderByDescending(p => p.Date).ToListAsync();
        }

        public Task<int> SavePaymentAsync(Payment payment)
        {
            if (payment.Id != 0)
                return _database.UpdateAsync(payment);
            else
                return _database.InsertAsync(payment);
        }

        public Task<int> DeletePaymentAsync(Payment payment)
        {
            return _database.DeleteAsync(payment);
        }

        public Task<List<Expense>> GetExpensesAsync()
        {
            return _database.Table<Expense>().OrderByDescending(e => e.Date).ToListAsync();
        }

        public Task<int> SaveExpenseAsync(Expense expense)
        {
            if (expense.Id != 0)
                return _database.UpdateAsync(expense);
            else
                return _database.InsertAsync(expense);
        }

        public Task<int> DeleteExpenseAsync(Expense expense)
        {
            return _database.DeleteAsync(expense);
        }

    }
}