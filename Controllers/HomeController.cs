using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryWeb.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace InventoryWeb.Controllers;

public class HomeController : Controller
{
    string connString = @"Server=localhost\SQLEXPRESS;Database=InventoryDB;Trusted_Connection=True;TrustServerCertificate=True;";
public IActionResult Index(string searchString)
{
    List<Product> products = new List<Product>();
    using (SqlConnection conn = new SqlConnection(connString))
    {
        // Search string ပါရင် WHERE clause နဲ့ ရှာမယ်၊ မပါရင် အကုန်ပြမယ်
        string query = "SELECT * FROM Products";
        if (!string.IsNullOrEmpty(searchString))
        {
            query += " WHERE Name LIKE @name";
        }

        SqlCommand cmd = new SqlCommand(query, conn);
        if (!string.IsNullOrEmpty(searchString))
        {
            cmd.Parameters.AddWithValue("@name", "%" + searchString + "%");
        }

        conn.Open();
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                products.Add(new Product {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString()!,
                    Price = (decimal)reader["Price"],
                    Quantity = (int)reader["Quantity"]
                });
            }
        }
    }
    return View(products);
}
    // ၁။ Form စာမျက်နှာကို ပြသရန်
public IActionResult Create()
{
    return View();
}

// ၂။ Form က ပို့လိုက်သော Data ကို Database ထဲ သိမ်းရန်
[HttpPost]
public IActionResult Create(Product product)
{
    using (SqlConnection conn = new SqlConnection(connString))
    {
        string query = "INSERT INTO Products (Name, Price, Quantity) VALUES (@n, @p, @q)";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@n", product.Name);
        cmd.Parameters.AddWithValue("@p", product.Price);
        cmd.Parameters.AddWithValue("@q", product.Quantity);
        
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    return RedirectToAction("Index"); // သိမ်းပြီးရင် Main Page ကို ပြန်သွားမယ်
}

// --- UPDATE ပိုင်း ---
// ၁။ ပြင်မည့်ပစ္စည်းရဲ့ အချက်အလက်ဟောင်းကို Form မှာ အရင်ပြရန်
public IActionResult Edit(int id)
{
    Product? product = null;
    using (SqlConnection conn = new SqlConnection(connString))
    {
        SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                product = new Product {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString()!,
                    Price = (decimal)reader["Price"],
                    Quantity = (int)reader["Quantity"]
                };
            }
        }
    }
    return View(product);
}

// ၂။ Form ကပြင်လိုက်တဲ့ Data အသစ်ကို Database ထဲ Update လုပ်ရန်
[HttpPost]
public IActionResult Edit(Product product)
{
    using (SqlConnection conn = new SqlConnection(connString))
    {
        string query = "UPDATE Products SET Name=@n, Price=@p, Quantity=@q WHERE Id=@id";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@n", product.Name);
        cmd.Parameters.AddWithValue("@p", product.Price);
        cmd.Parameters.AddWithValue("@q", product.Quantity);
        cmd.Parameters.AddWithValue("@id", product.Id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    return RedirectToAction("Index");
}

// --- DELETE ပိုင်း ---
public IActionResult Delete(int id)
{
    using (SqlConnection conn = new SqlConnection(connString))
    {
        SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE Id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    return RedirectToAction("Index");
}

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
