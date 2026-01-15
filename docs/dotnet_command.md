1. 버전: dotnet --version  또는 dotnet --info
2. 닷넷 템플릿 조회: dotnet new list
3. 프로젝트 생성: dotnet new web -n GameStore.Api
4. 프로젝트 빌드: dotnet build
5. 프로젝트 실행: dotnet run

6. 객체에 대한 테이블 생성 
    - dotnet ef migrations add InitialCreate --output-dir Data\Migrations 
    - dotnet ef database update