using learning_graphql.Types.Queries;

namespace learning_graphql.Types.Mutations
{
    public class CourseResult
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Subject Subject { get; set; }
        public Guid InstructorId { get; set; }
    }
}
