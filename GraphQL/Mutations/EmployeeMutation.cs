using GraphQL;
using GraphQL.Types;
using GraphQLPrueba2.Data.Models;
using GraphQLPrueba2.Data.Respositories;
using GraphQLPrueba2.GraphQL.Types;

namespace GraphQLPrueba2.GraphQL.Mutations
{
    public class EmployeeMutation : ObjectGraphType
    {
        public EmployeeMutation(EmployeeRepository repository)
        {
            Field<EmployeeType>(
                "addEmployee",
                "Is used to add a new employee to the database",
                arguments: new QueryArguments(
                    new QueryArgument<NonNullGraphType<EmployeeInputType>> { Name = "employee", Description = "Employee input parameter." }
                    ),
                resolve: context =>
                {
                    var employee = context.GetArgument<Employee>("employee");
                    if (employee != null)
                    {
                        return repository.AddEmployee(employee);
                    }
                    return null;
                });

            Field<EmployeeType>(
                "updateEmployee",
                "Is used to update an existing employee from the database",
                arguments: new QueryArguments(
                    new QueryArgument<NonNullGraphType<IdGraphType>> { Name = "id", Description = "Id of the employee that needs to be updated." },
                    new QueryArgument<NonNullGraphType<EmployeeInputType>> { Name = "employee", Description = "Employee input parameter." }
                    ),
                resolve: context =>
                {
                    var id = context.GetArgument<int>("id");
                    var employee = context.GetArgument<Employee>("employee");
                    if (employee != null)
                    {
                        return repository.UpdateEmployee(id, employee);
                    }
                    return null;
                });

            Field<EmployeeType>(
                "deleteEmployee",
                "Is used to delete an existing employee from the database",
                arguments: new QueryArguments(
                    new QueryArgument<NonNullGraphType<IdGraphType>> { Name = "id", Description = "Id of the employee that needs to be deleted." }
                    ),
                resolve: context =>
                {
                    var id = context.GetArgument<int>("id");
                    repository.DeleteEmployee(id);
                    return true;
                });
        }
    }
}
