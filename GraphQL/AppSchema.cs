using GraphQL.Types;
using GraphQLPrueba2.GraphQL.Mutations;
using GraphQLPrueba2.GraphQL.Queries;

namespace GraphQLPrueba2.GraphQL
{
    public class AppSchema : Schema
    {
        public AppSchema(EmployeeQuery query, EmployeeMutation mutation)
        {
            this.Query = query;
            this.Mutation = mutation;
        }
    }
}
