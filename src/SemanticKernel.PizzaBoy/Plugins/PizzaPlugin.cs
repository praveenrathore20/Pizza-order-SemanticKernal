using System;
using System.ComponentModel;
using System.Linq;
using System.Collections.Generic;
using Microsoft.SemanticKernel;

namespace SemanticKernel.PizzaBoy.Plugins;

public class PizzaPlugin
{
    private readonly string[]  _ingredients = new[]
    {
        "tomato",
        "mozzarella",
        "mushrooms",
        "cooked ham",
        "cured ham",
        "sausage",
        "fries",
        "burrata cheese",
        "pineapple"
    };

    private OrderModel order = new();

    [KernelFunction("get_order")]
    [Description("Gets the current order")]
    public async Task<OrderModel> GetOrderAsync() 
    {
        await Task.Delay(1000);
        return order;
    }

    [KernelFunction("add_ingredients")]
    [Description("Adds ingredients to the order's pizza")]
    public async Task AddIngredientsAsync(string[] ingredients)
    {
        await Task.Delay(1000);
        foreach (var ingredient in ingredients)
        {
            if (!_ingredients.Contains(ingredient))
            {
                throw new ArgumentException($"Ingredient {ingredient} is not valid");
            }
        }
        order?.Pizza?.Ingredients.AddRange(ingredients);
    }

    [KernelFunction("change_order_status")]
    [Description("Changes the current order status")]
    public async Task<OrderModel> ChangeOrderStatus(OrderModel.OrderStatus status)
    {
        await Task.Delay(1000);
        order.Status = status;
        return order;
    }

    [KernelFunction("get_order_status")]
    [Description("Gets the current order status")]
    public async Task<OrderModel.OrderStatus> GetOrderStatus()
    {
        await Task.Delay(1000);
        return order.Status;
    }

    [KernelFunction("create_order")]
    [Description("Creates a new order")]
    public async Task<OrderModel> CreateNewOrderAsync(string[]? ingredients)
    {
        await Task.Delay(1000);
        order = new();
        if (ingredients != null && ingredients.Length > 0)
        {
            order.Pizza.Ingredients.AddRange(ingredients);
        }
        return order;
    }

    public class OrderModel 
    {
        public PizzaModel? Pizza { get; set; } = new();
        public OrderStatus Status { get; set; }
        public enum OrderStatus {
            Pending,
            Delivery,
            Delivered
        }
    }
    
    public class PizzaModel 
    {
        public List<string> Ingredients { get; set; } = new();
    }
}
