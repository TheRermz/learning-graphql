namespace learning_graphql.Types.Queries
{
    public enum Subject
    {
        Mathematics,
        Science,
        History,
    }

    public class CourseType
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required Subject Subject { get; set; }
        [GraphQLNonNullType]
        public required InstructorType Instructor { get; set; }
        public IEnumerable<StudentType>? Students { get; set; }
    }
}
