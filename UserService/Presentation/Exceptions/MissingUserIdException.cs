namespace UserService.Presentation.Exceptions;

public class MissingUserIdException() : Exception("Authentication is required. Set the 'user_id' header");