using GraphQL.Types;

namespace GraphQLPrueba2.GraphQL.Types
{
    public class EmployeeInputType : InputObjectGraphType
    {
        public EmployeeInputType()
        {
            Name = "EmployeeInputType";
            Field<StringGraphType>("FirstName");
            Field<StringGraphType>("LastName");
            Field<StringGraphType>("Email");
            Field<ListGraphType<ReviewInputType>>("Reviews");
        }
    }
}
