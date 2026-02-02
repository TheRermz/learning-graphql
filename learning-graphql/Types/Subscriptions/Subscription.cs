using learning_graphql.Types.Mutations;

namespace learning_graphql.Types.Subscriptions
{
    public class Subscription
    {
        [Subscribe]
        public CourseResult CourseCreated([EventMessage] CourseResult course) => course;
        [Subscribe]
        public CourseResult CourseUpdated([EventMessage] CourseResult courseUpdated) => courseUpdated;
    }
}
