This repository contains sample code from three C#/.NET projects I have worked on.

## Projects

### 1. CustomerRiskOnBoarding
Project purpose
	AML System has table for Customer with risk score and ETL proccess excutes or initiates the ScoreProfiling 
	whcih generate score for customer depending if theyre in watchlist or highrisk location.
	Customer risk profile API let Compliance Get Customer risk score when clients is onboarding whether 
	theyre opening a new account or new  comers

Role: Developed API that pull Customer profile and validate if highrisk , lowrisk or simply no record.
Technologies: C#, ASP.NET Core, .NET 6, SQL Server, ETL (SSIS).

