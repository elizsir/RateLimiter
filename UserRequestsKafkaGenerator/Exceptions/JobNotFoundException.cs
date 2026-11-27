namespace UserRequestsKafkaGenerator.Exceptions;

public class JobNotFoundException() : Exception("Job with this user_id and endpoint was not found");
