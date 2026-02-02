// using learning_graphql.Types.Queries;
using learning_graphql.Types.Mutations;

var builder = WebApplication.CreateBuilder(args);

builder.AddGraphQL().AddTypes().AddMutationType<Mutation>();

var app = builder.Build();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);
