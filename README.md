# CodaQue.Connect

Extends the set of `DbProviderFactory` Select methods.

Provides database configuration classes:
- `ServerInfo`;
- `DatabaseInfo`;
- `SchemaInfo`.

Contains:
- `ConnectionStringParameters` class which is used to build the connection string;
- `ConnectionInfo` and `DbQueryInfo` classes;
- `IDbProviderAdapter` interface and `DbProviderAdapter` abstract class as base for DBMS-specific provider implementations (see [EcoSQL.Dbms](https://github.com/Sleddie/EcoSQL.Dbms)).

---

### Target frameworks:

- .NET Standard 2.1;
- .NET Core 3.0;
- .NET 5.0;
- .NET 6.0;
- .NET 10.0.

### Dependencies

| Package | Version | Applicable target frameworks |
|---|---:|---|
| [CodaQue.Request](https://www.nuget.org/packages/CodaQue.Request) | 1.0.2 | all supported |
| [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations) | 5.0.0 | `.NET Standard`\* |
| [System.Text.Json](https://www.nuget.org/packages/System.Text.Json) | 11.0.1 | `.NET Standard`\*, `.NET Core`\*\*, `.NET` < 6.0\*\*\* |
 
\* **`.NET Standard`** - target frameworks with `'.NETStandard'` identifier.  
\*\* **`.NET Core`** - target framework with `'.NETCoreApp'` identifier (earlier than .NET 5.0).  
\*\*\* **`.NET` < 6.0** - the package is required for .NET 5.x and is not required for .NET 6.0 and later.  

---

### License

Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.