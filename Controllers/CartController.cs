using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using 水果練習.Dto;
using 水果練習.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace 水果練習.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class CartController : ControllerBase
    {
        private readonly FruitContext _fruitContext;

        public CartController(FruitContext fruitContext)
        {
            _fruitContext = fruitContext;
        }


        // GET: api/<CartController>
        [HttpGet]
        public IEnumerable<CartListDto> Get()
        {
            var result = from a in _fruitContext.Cart
                         .Include(c => c.Fruit)
                         select new CartListDto
                         {
                             FruitId = a.Fruit.Id,
                             Quantity = a.Quantity,
                             Name = a.Fruit.Name,
                             Price = a.Fruit.Price,
                         };
            return result;
        }

        // GET api/<CartController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CartController>
        [HttpPost]
        public string Post([FromBody] AddCartDto value)
        {
            //檢查該品項購物車是否存在
            bool checkExist = _fruitContext.Cart.Any(a => a.FruitId == value.FruitId);
            //檢查庫存
            bool checkQuantity = _fruitContext.Fruit
                .Any(n => n.Id == value.FruitId && n.Quantity >= value.Quantity);
            var getCartFruit = (from a in _fruitContext.Cart
                                where a.FruitId == value.FruitId
                                select a).SingleOrDefault();
            var getFruitFruit = (from a in _fruitContext.Fruit
                                 where a.Id == value.FruitId
                                 select a).SingleOrDefault();
            if (checkExist)
            {
                
                if (getCartFruit != null && getFruitFruit!=null)
                {
                    if (checkQuantity)
                    {
                        getCartFruit.Quantity += value.Quantity;
                        getFruitFruit.Quantity -= value.Quantity;
                        _fruitContext.Cart.Update(getCartFruit);
                        _fruitContext.Fruit.Update(getFruitFruit);
                        _fruitContext.SaveChanges();

                        return "購物車修改完成!";
                    }
                    else
                        return "該品項庫存不夠!";
                }
                return "錯誤";
            }
            else
            {
                if (checkQuantity && getFruitFruit!=null)
                {
                    //將該水果加入購物車
                    var insert = new Cart
                    {
                        FruitId = value.FruitId,
                        Quantity = value.Quantity,
                    };
                    getFruitFruit.Quantity -= value.Quantity;
                    _fruitContext.Cart.Add(insert);
                    _fruitContext.Fruit.Update(getFruitFruit);
                    _fruitContext.SaveChanges();
                    return "已加入購物車!";
                }
                else
                {
                    return "查無此商品!";
                }
            }
                
        }

        // PUT api/<CartController>/5
        [HttpPut("{id}")]
        public void Put(string id, [FromBody] CartListDto value)
        {
            //修改購物車時檢查庫存


        }

        [HttpPatch("{id}")]
        public string Patch(string id, [FromBody] JsonPatchDocument value)
        {
            
            var update = (from a in _fruitContext.Cart
                         where a.FruitId == id
                         select a).SingleOrDefault();

            if (update != null) 
            {
                //修改購物車時檢查庫存
                bool checkQuantity = _fruitContext.Fruit
                    .Any(n => n.Name == update.FruitId && n.Quantity >= update.Quantity);
                if(checkQuantity)
                {
                    value.ApplyTo(update);

                    _fruitContext.Cart.Update(update);
                    _fruitContext.SaveChanges();

                    return "購物車修改完成!";
                }
                else
                    return "該品項庫存不夠!";
            }
            else
                return "找不到該品項,請重新加入購物車!";
        }





        // DELETE api/<CartController>/5
        [HttpDelete("{id}")]
        public string Delete(string id)
        {
            var cartDelete = (from a in _fruitContext.Cart
                          where a.FruitId == id
                          select a).SingleOrDefault();
            var updateFruit = (from a in _fruitContext.Fruit
                               where a.Id == id
                               select a).SingleOrDefault();
            if (cartDelete != null && updateFruit != null)
            {
                updateFruit.Quantity += cartDelete.Quantity;

                _fruitContext.Fruit.Update(updateFruit);
                _fruitContext.Cart.Remove(cartDelete);
                _fruitContext.SaveChanges();

                return "品項移除成功!";
            }
            else
                return "該品項不存在!";
        }
    }
}
