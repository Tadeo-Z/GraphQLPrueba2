using GraphQL.Types;

namespace GraphQLPrueba2.GraphQL.Types
{
    public class ReviewInputType : InputObjectGraphType
    {
        public ReviewInputType()
        {
            Name = "ReviewInputType";
            Field<IntGraphType>("Rate");
            Field<StringGraphType>("Comment");
        }
    }
}
