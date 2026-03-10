using GraphQL;
using GraphQL.Types;
using GraphQLPrueba2.Data.Respositories;
using GraphQLPrueba2.GraphQL.Types;

namespace GraphQLPrueba2.GraphQL.Queries
{
    public class EmployeeQuery : ObjectGraphType
    {
        public EmployeeQuery(EmployeeRepository repository)
        {
            Field<ListGraphType<EmployeeType>>(
                "employees",
                "Return all the employees",
                resolve: context => repository.GetAllEmployees());

            Field<EmployeeType>(
                "employee",
                "Return a single employee by id",
                new QueryArguments(new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id", Description = "Employee id" }),
                resolve: context => repository.GetEmployeeById(context.GetArgument("id", int.MinValue)));
        }
    }
}
