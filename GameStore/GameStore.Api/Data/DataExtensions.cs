using System;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    // db 마이그레이션을 수행하는 확장 메서드
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        context.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        // SQLite 데이터베이스 컨텍스트 구성 및 시딩 설정
        var connString ="Data Source=GameStore.db";
        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _)=>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre{ Name = "Fighting" },
                        new Genre{ Name = "Action" },
                        new Genre{ Name = "RPG" },
                        new Genre{ Name = "Sports" }
                    );
                    context.SaveChanges(); 
                }
            })
        );
    }
}
