using AddisEatsNew.Api.DTOs;
using AddisEatsNew.Api.Models;
using AddisEatsNew.Api.Common;
using Microsoft.AspNetCore.Mvc;
using AddisEatsNew.Api.Services.OrderServices;
using Microsoft.AspNetCore.Http.HttpResults;
namespace AddisEatsNew.Api.Controllers
{

    [ApiController]
    [Route("Api/[controller]")]
    public class OrderControllers  : ControllerBase
    {
        private  IOrderServices _orderServices;

        public OrderControllers(IOrderServices orderServices)
        {
            _orderServices = orderServices;
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _orderServices.GetById(id);
            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        /// <summary>
        /// Places a new order for delivery
        /// </summary>
        /// 
        /// <param name="request">
        /// Contains the resturant, delivery area and order items.
        /// </param>
        /// 
        ///  <response code ="201">
        /// The order was successfully Placed.
        /// </response>
        /// 
        /// <response code ="400">
        /// The Submitted request contains invalid data,
        /// </response>
        /// 
        ///  <response code ="404">
        /// The requested resturant can't be found.
        /// </response>
        /// 
        ///  <response code ="409">
        /// The order conflicts with the currebt restaurant state.
        /// </response>
        /// 
        /// <returns></returns>







        [HttpPost()]

        [ProducesResponseType(
            typeof(Order),
            StatusCodes.Status201Created
            )]

        [ProducesResponseType(
            typeof(ValidationProblemDetails),
            StatusCodes.Status400BadRequest
            )]


        [ProducesResponseType(
            typeof(ProblemDetails),
            StatusCodes.Status404NotFound
            )]


        [ProducesResponseType(
            typeof(ProblemDetails),
            StatusCodes.Status409Conflict
            )]



        public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)
        {

            var result = _orderServices.CreateOrder(createDTO);
            if (!result.IsSuccess)
            {
                return Problem(
                    title: result.Error?.Message,
                    statusCode: result.Error?.Status,
                    detail: result.Error?.Code
                    );
            }
            var order = result.Value;

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                order
                );
            //var order = _orderServices.CreateOrder(createDTO);
           // return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
           // return Ok(order);
        }
    }
}
