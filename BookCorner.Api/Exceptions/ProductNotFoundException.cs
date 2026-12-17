namespace BookCorner.Api.Exceptions;

public class ProductNotFoundException(string message) : Exception(message);
