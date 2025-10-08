using Microsoft.AspNetCore.Mvc;
using 水果練習.Model;
using 水果練習.Dto;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.JsonPatch;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace 水果練習.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitController : ControllerBase
    {
        private readonly FruitContext _fruitContext;

        public FruitController(FruitContext fruitContext)
        {
            _fruitContext = fruitContext;
        }

        // GET: api/<FruitController>
        [HttpGet]
        public IEnumerable<FruitCreateDto> Get()
        {
            var result = from a in _fruitContext.Fruit
                         select new FruitCreateDto
                         {
                             Id = a.Id,
                             Name = a.Name,
                             Price = a.Price,
                             Quantity = a.Quantity,
                         };
            return result;
        }

        // GET api/<FruitController>/5
        [HttpGet("{id}")]
        public IEnumerable<FruitCreateDto> Get(string id)
        {
            var result = from a in _fruitContext.Fruit
                         where a.Id == id
                         select new FruitCreateDto
                         {
                             Id = a.Id,
                             Name = a.Name,
                             Price = a.Price,
                             Quantity = a.Quantity,
                         };

            return result;
        }

        // POST api/<FruitController>
        [HttpPost]
        public string Post([FromBody] FruitCreateDto value)
        {
            Fruit insert = new Fruit
            {
                Id = value.Id,
                Name = value.Name,
                Price = value.Price,
                Quantity = value.Quantity,
            };

            _fruitContext.Add(insert);
            _fruitContext.SaveChanges();

            return "新增完成";
        }



        [HttpPatch("{id}")]
        public string Patch(string id,[FromBody] JsonPatchDocument value)
        {
            var update = (from a in _fruitContext.Fruit
                          where a.Id == id
                          select a).SingleOrDefault();

            if (update != null)
            {
                value.ApplyTo(update);

                _fruitContext.Fruit.Update(update);
                _fruitContext.SaveChanges();
                return "局部更新成功";
            }
            else
                return "更新失敗";
        }
        
        


        // PUT api/<FruitController>/5
        [HttpPut("{id}")]
        public string Put(string id, [FromBody] Fruit value)
        {
            var update = (from a in _fruitContext.Fruit
                          where a.Id == id
                          select a).SingleOrDefault();

            if (update != null)
            {
                //_fruitContext.Entry(value).State = EntityState.Modified;
                _fruitContext.Fruit.Update(update).CurrentValues.SetValues(value);
                _fruitContext.SaveChanges();
                return "更新完成";
            }
            else return "更新失敗";
        }

        // DELETE api/<FruitController>/5
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            var delete = (from a in _fruitContext.Fruit
                         where a.Id == id
                         select a).SingleOrDefault();
            if(delete != null)
            {
                _fruitContext.Fruit.Remove(delete);
                _fruitContext.SaveChanges();
            }
        }

        //刪除多筆
        [HttpDelete("list/{ids}")]
        public void DeleteList(string ids)
        {
            var deleteList = JsonSerializer.Deserialize<List<string>>(ids);

            var delete = from a in _fruitContext.Fruit
                         where deleteList.Contains(a.Id)
                         select a;

            _fruitContext.Fruit.RemoveRange(delete);
            _fruitContext.SaveChanges();
        }
    }
}
