using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace ProductsApp.Tests
{
    /// <summary>Runs the Web API in memory, without IIS.</summary>
    [TestClass]
    public class ProductsApiTests
    {
        private HttpClient _client;

        [TestInitialize]
        public void Start()
        {
            var config = new HttpConfiguration();
            WebApiConfig.Register(config);
            _client = new HttpClient(new HttpServer(config)) { BaseAddress = new Uri("http://test/") };
        }

        [TestCleanup]
        public void Stop() => _client.Dispose();

        [TestMethod]
        public async Task Lists_all_products()
        {
            var products = JArray.Parse(await _client.GetStringAsync("api/products"));

            Assert.AreEqual(3, products.Count);
        }

        [TestMethod]
        public async Task Finds_one_product()
        {
            var product = JObject.Parse(await _client.GetStringAsync("api/products/2"));

            Assert.AreEqual("Yo-yo", (string)product["Name"]);
            Assert.AreEqual(3.75m, (decimal)product["Price"]);
        }

        [TestMethod]
        public async Task An_unknown_product_is_not_found()
        {
            var response = await _client.GetAsync("api/products/99");

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
