namespace UserRequestsKafkaGenerator.Exceptions;

public class JobAlreadyExistsException() : Exception("Job with this user_id and endpoint already exists");
