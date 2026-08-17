namespace sim_cleaning_manager.Constants;

public static class ApiConfig
{
	public const string BaseUrl = "https://carpet-data.sirverdata.top";

	public const string LoginEndpoint = "/auth/login";
	public const string MeEndpoint = "/auth/me";
	public static readonly string[] SignupEndpoints = ["/auth/signup", "/auth/register", "/api/auth/signup", "/api/auth/register", "/signup"];
	public static readonly string[] CustomersEndpoints = ["/customers", "/api/customers"];
	public static readonly string[] OrdersEndpoints = ["/orders", "/api/orders"];
	public static readonly string[] VehiclesEndpoints = ["/vehicles", "/api/vehicles"];
	public static readonly string[] AreasEndpoints = ["/areas", "/api/areas"];
	public static readonly string[] ProductsEndpoints = ["/products", "/api/products"];
}
