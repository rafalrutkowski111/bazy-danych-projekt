using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using OnlineStore.Data.Contexts;
using OnlineStore.Data.Models.Mongo.Documents;
using System.Diagnostics;

namespace OnlineStore.API.Controllers
{
    [ApiController]
    [Route("api/mongo")]
    public class MongoController : ControllerBase
    {
        private readonly MongoContext _mongo;

        public MongoController(MongoContext mongo)
        {
            _mongo = mongo;
        }

        [HttpPost("product")]
        public async Task<IActionResult> AddProduct()
        {
            var product = new ProductDocument
            {
                Name = "Test Product Mongo " + Guid.NewGuid(),
                Description = "Test",
                Price = 99,
                StockAvailable = 10,
                Category = "Default",
                Brand = "Default"
            };

            await _mongo.Products.InsertOneAsync(product);

            return Ok(product);
        }

        [HttpGet("product")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _mongo.Products
                .Find(_ => true)
                .ToListAsync();

            return Ok(products);
        }


        [HttpDelete("clear")]
        public async Task<IActionResult> Clear()
        {
            await _mongo.Products.DeleteManyAsync(_ => true);
            return Ok("Mongo cleared");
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
                    var batch = new List<ProductDocument>();
                    for (int j = 0; j < size; j++)
                    {
                        batch.Add(new ProductDocument
                        {
                            Name = "Insert Test " + Guid.NewGuid(),
                            Description = "Test",
                            Price = 50,
                            StockAvailable = 10,
                            Category = "Default",
                            Brand = "Default"
                        });
                    }

                    var sw = Stopwatch.StartNew();
                    await _mongo.Products.InsertManyAsync(batch);
                    sw.Stop();

                    totalMs += sw.ElapsedMilliseconds;

                    await _mongo.Products.DeleteManyAsync(_ => true);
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
                    var batch = new List<ProductDocument>();
                    for (int j = 0; j < size; j++)
                    {
                        batch.Add(new ProductDocument
                        {
                            Name = "Update Test " + Guid.NewGuid(),
                            Description = "Test",
                            Price = 50,
                            StockAvailable = 10,
                            Category = "Default",
                            Brand = "Default"
                        });
                    }

                    await _mongo.Products.InsertManyAsync(batch);

                    var filter = Builders<ProductDocument>.Filter.Empty;
                    var update = Builders<ProductDocument>.Update.Inc(x => x.Price, 1);

                    var sw = Stopwatch.StartNew();
                    await _mongo.Products.UpdateManyAsync(filter, update);
                    sw.Stop();

                    totalMs += sw.ElapsedMilliseconds;

                    await _mongo.Products.DeleteManyAsync(_ => true);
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
        public async Task<IActionResult> TestDelete()
        {
            int[] sizes = { 1, 100, 2000, 4000, 8000, 20000 };
            var results = new List<object>();

            foreach (var size in sizes)
            {
                var times = new List<long>();

                for (int i = 0; i < 10; i++)
                {
                    var batch = new List<ProductDocument>();
                    for (int j = 0; j < size; j++)
                    {
                        batch.Add(new ProductDocument
                        {
                            Name = "Delete Test",
                            Description = "Test",
                            Price = 10,
                            StockAvailable = 1,
                            Category = "Default",
                            Brand = "Default"
                        });
                    }

                    await _mongo.Products.InsertManyAsync(batch);

                    var sw = Stopwatch.StartNew();
                    await _mongo.Products.DeleteManyAsync(_ => true);
                    sw.Stop();

                    times.Add(sw.ElapsedMilliseconds);
                }

                results.Add(new
                {
                    Records = size,
                    AverageMs = (long)times.Average()
                });
            }

            return Ok(results);
        }

        // wstaw próbkę -> select (scan + where z indeksem) -> usuń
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
                var batch = new List<ProductDocument>();
                for (int j = 0; j < count; j++)
                {
                    batch.Add(new ProductDocument
                    {
                        Name = "Select test",
                        Description = "Select",
                        Price = j % 2 == 0 ? 5 : 50, // część spełnia filtr
                        StockAvailable = 1,
                        Category = "Default",
                        Brand = "Default"
                    });
                }

                await _mongo.Products.InsertManyAsync(batch);

                // SELECT bez filtra (collection scan)
                for (int i = 0; i < 10; i++)
                {
                    var sw = Stopwatch.StartNew();

                    await _mongo.Products
                        .Find(_ => true)
                        .ToListAsync();

                    sw.Stop();
                    scanTimes.Add(sw.ElapsedMilliseconds);
                }

                // SELECT z filtrem (możliwy indeks)
                for (int i = 0; i < 10; i++)
                {
                    var sw = Stopwatch.StartNew();

                    await _mongo.Products
                        .Find(p => p.Price > 10)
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

                await _mongo.Products.DeleteManyAsync(_ => true);
            }

            return Ok(results);
        }

    }
}
