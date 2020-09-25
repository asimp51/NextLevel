using Abp.Dependency;
using GraphQL;
using GraphQL.Types;
using GRC.Queries.Container;

namespace GRC.Schemas
{
    public class MainSchema : Schema, ITransientDependency
    {
        public MainSchema(IDependencyResolver resolver) :
            base(resolver)
        {
            Query = resolver.Resolve<QueryContainer>();
        }
    }
}