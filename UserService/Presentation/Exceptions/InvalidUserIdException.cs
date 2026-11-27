namespace UserService.Presentation.Exceptions;

public class InvalidUserIdException() : Exception("The 'user_id' header must be a positive integer");
