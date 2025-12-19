using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Data.Contexts;
using OnlineStore.Data.Models.Postgres;
using System.Diagnostics;

namespace OnlineStore.API.Controllers
{
    [ApiController]
    [Route("api/postgres")]
    public class PostgresController : ControllerBase
    {
        private readonly PostgresContext _db;

        public PostgresController(PostgresContext db)
        {
            _db = db;
        }

        [HttpPost("product")]
        public async Task<IActionResult> AddProduct()
        {
            var p = new Product
            {
                Name = "Test Product Postgres " + Guid.NewGuid(),
                Description = "Test",
                Price = 99,
                Stock = 10,
                BrandId = 1,
                CategoryId = 1
            };

            _db.Products.Add(p);
            await _db.SaveChangesAsync();

            return Ok(p);
        }

        [HttpGet("product")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _db.Products
                .AsNoTracking()
                .ToListAsync();

            return Ok(products);
        }


        [HttpDelete("clear")]
        public async Task<IActionResult> ClearDatabase()
        {
            _db.Products.RemoveRange(_db.Products);
            await _db.SaveChangesAsync();
            return Ok("Database cleared");
        }

        // dodajemy(mierzymy) -> usuwamy
        [HttpPost("tests/insert")]
        public async Task<IActionResult> TestInsert([FromBody] int[] sizes)
        {
            var results = new List<object>();

            foreach (var size in sizes)
            {
                long totalMs = 0;

                for (int i = 0; i < 10; i++)
                {
                    var stopwatch = Stopwatch.StartNew();

                    var products = new List<Product>();
                    for (int j = 0; j < size; j++)
                    {
                        products.Add(new Product
                        {
                            Name = "Test Product " + Guid.NewGuid(),
                            Description = "Test",
                            Price = 50,
                            Stock = 10,
                            BrandId = 1,
                            CategoryId = 1
                        });
                    }

                    _db.Products.AddRange(products);
                    await _db.SaveChangesAsync();

                    stopwatch.Stop();
                    totalMs += stopwatch.ElapsedMilliseconds;

                    _db.Products.RemoveRange(_db.Products);
                    await _db.SaveChangesAsync();
                }

                results.Add(new
                {
                    Records = size,
                    AverageMs = totalMs / 10
                });
            }

            return Ok(results);
        }

        // wstaw próbkę -> aktualizuj(mierzymy) -> usuń
        [HttpPost("tests/update")]
        public async Task<IActionResult> TestUpdate([FromBody] int[] sizes)
        {
            var results = new List<object>();

            foreach (var size in sizes)
            {
                long totalMs = 0;

                for (int i = 0; i < 10; i++)
                {
                    var items = new List<Product>();
                    for (int j = 0; j < size; j++)
                    {
                        items.Add(new Product
                        {
                            Name = "Update Test " + Guid.NewGuid(),
                            Description = "Test",
                            Price = 50,
                            Stock = 10,
                            BrandId = 1,
                            CategoryId = 1
                        });
                    }

                    _db.Products.AddRange(items);
                    await _db.SaveChangesAsync();

                    var stopwatch = Stopwatch.StartNew();

                    foreach (var p in items)
                    {
                        p.Price += 1;
                    }

                    await _db.SaveChangesAsync();

                    stopwatch.Stop();
                    totalMs += stopwatch.ElapsedMilliseconds;

                    _db.Products.RemoveRange(_db.Products);
                    await _db.SaveChangesAsync();
                }

                results.Add(new
                {
                    Records = size,
                    AverageMs = totalMs / 10
                });
            }

            return Ok(results);
        }

        //wstaw próbkę → delete(zmierz)
        [HttpPost("tests/delete")]
        public async Task<IActionResult> DeleteTest()
        {
            int[] recordCounts = { 1, 100, 2000, 4000, 8000, 20000 };
            var results = new List<object>();

            foreach (int count in recordCounts)
            {
                var times = new List<long>();

                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < count; j++)
                    {
                        _db.Products.Add(new Product
                        {
                            Name = "Test",
                            Description = "Delete test",
                            Price = 10,
                            Stock = 1,
                            CategoryId = 1,
                            BrandId = 1
                        });
                    }

                    await _db.SaveChangesAsync();

                    var sw = Stopwatch.StartNew();

                    _db.Products.RemoveRange(_db.Products);
                    await _db.SaveChangesAsync();

                    sw.Stop();
                    times.Add(sw.ElapsedMilliseconds);
                }

                results.Add(new
                {
                    records = count,
                    averageMs = (long)times.Average()
                });
            }

            return Ok(results);
        }

        [HttpPost("tests/select")]
        public async Task<IActionResult> TestSelect()
        {
            int[] recordCounts = { 1, 100, 2000, 4000, 8000, 20000 };
            var results = new List<object>();

            foreach (int count in recordCounts)
            {
                var scanTimes = new List<long>();
                var whereTimes = new List<long>();

                // wstaw próbkę
                for (int j = 0; j < count; j++)
                {
                    _db.Products.Add(new Product
                    {
                        Name = "Select test",
                        Description = "Select",
                        Price = j % 2 == 0 ? 5 : 50, // część spełnia WHERE
                        Stock = 1,
                        CategoryId = 1,
                        BrandId = 1
                    });
                }
                await _db.SaveChangesAsync();

                // SELECT bez WHERE (pełny scan)
                for (int i = 0; i < 10; i++)
                {
                    var sw = Stopwatch.StartNew();

                    await _db.Products
                        .AsNoTracking()
                        .ToListAsync();

                    sw.Stop();
                    scanTimes.Add(sw.ElapsedMilliseconds);
                }

                // SELECT z WHERE (możliwy indeks)
                for (int i = 0; i < 10; i++)
                {
                    var sw = Stopwatch.StartNew();

                    await _db.Products
                        .Where(p => p.Price > 10)
                        .AsNoTracking()
                        .ToListAsync();

                    sw.Stop();
                    whereTimes.Add(sw.ElapsedMilliseconds);
                }

                results.Add(new
                {
                    records = count,
                    scanAvgMs = (long)scanTimes.Average(),
                    whereAvgMs = (long)whereTimes.Average()
                });

                _db.Products.RemoveRange(_db.Products);
                await _db.SaveChangesAsync();
            }

            return Ok(results);
        }

    }
}
