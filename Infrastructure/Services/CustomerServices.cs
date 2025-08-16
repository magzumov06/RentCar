using System.Net;
using Dapper;
using Domain.DTOs.Customers;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responce;

namespace Infrastructure.Services;

public class CustomerServices(Datacontex context):ICustomerSevices
{
    public Responce<string> CreateCustomer(CreateCustomerDto customer)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        insert into Customers(FullName,Phone,Email,CreatedDate,UpdatedDate)
        values (@FullName,@Phone,@Email,@CreatedDate,@UpdatedDate);
";
            var effect = connect.Execute(query, new
            {
                FullName = customer.FullName,
                Phone = customer.Phone,
                Email = customer.Email,
                CreatedDAte = DateTime.UtcNow,
                UpdatedDAte = DateTime.UtcNow
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.Created,"Customer added successfully")
                : new  Responce<string>(HttpStatusCode.BadRequest,"Customer not added");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError,"Error");
        }
    }

    public Responce<string> UpdateCustomer(UpdateCustomerDto customer)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        update Customers set  FullName = @FullName,Phone = @Phone,Email = @Email,UpdatedDate = @UpdatedDate 
        where Id = @Id";
            var effect = connect.Execute(query, new
            {
                FullName = customer.FullName,
                Phone = customer.Phone,
                Email = customer.Email,
                UpdatedDate = DateTime.UtcNow,
                Id = customer.Id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Customer updated successfully")
                : new  Responce<string>(HttpStatusCode.BadRequest,"Customer not updated");

        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError,"Error");
        }
    }

    public Responce<string> DeleteCustomer(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            delete from Customers where id=@Id;
";
            var effect= connect.Execute(query, new
            {
                Id = id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Customer deleted successfully")
                : new  Responce<string>(HttpStatusCode.BadRequest,"Customer not deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError,"Error");
        }
    }

    public Responce<List<GetCustomerDto>> GetCustomers()
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
            select * from Customers
";
            var res = connect.Query<Customers>(query).ToList();
            List<GetCustomerDto> customers = new();
            foreach (var c in res)
            {
                var customer = new GetCustomerDto()
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Email = c.Email,
                    CreateDate = c.CreateDate,
                    UpdateDate = c.UpdateDate
                };
                customers.Add(customer);
            }
            return customers.Any()
                ?new Responce<List<GetCustomerDto>>(customers)
                : new Responce<List<GetCustomerDto>>(HttpStatusCode.NotFound,"Customer not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<List<GetCustomerDto>>(HttpStatusCode.InternalServerError,"Error");
        }
    }

    public Responce<GetCustomerDto> GetCustomersById(int id)
    {
        try
        {
            using var connect = context.GetConnection();
            const string query = @"
        select * from Customers where id=@Id;";
            var c = connect.QueryFirst<Customers>(query, new { Id = id });
            var customer = new GetCustomerDto()
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                Email = c.Email,
                CreateDate = c.CreateDate,
                UpdateDate = c.UpdateDate
            };
            return new Responce<GetCustomerDto>(customer);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Responce<GetCustomerDto>(HttpStatusCode.InternalServerError, "Error server ");
        }
    }
}