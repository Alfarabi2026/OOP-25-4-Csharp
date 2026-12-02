using Microsoft.EntityFrameworkCore;
using WitcherWorld.Domain.Entities;
using WitcherWorld.Infrastructure.Data;

namespace WitcherWorld.Infrastructure.Data.Seed;

public static class WitcherWorldSeeder
{
    public static async Task SeedAsync(WitcherWorldDbContext context)
    {
        // Добавляем персонажей
        if (!await context.Characters.AnyAsync())
        {
            context.Characters.AddRange(
                new Character
                {
                    ImageUrl = "/images/geralt.png",
                    Name = "Геральт из Ривии",

                    Title = "Белый Волк",
                    Description = "Главный герой игры, ведьмак из Школы Волка.",
                    Gender = "Мужской",
                    Race = "Человек",
                    Affiliation = "Школа Волка",
                    IsPlayable = true
                },
                new Character
                {
                    ImageUrl = "/images/yennefer.png",
                    Name = "Йеннифэр из Венгерберга",
                    Title = "Чародейка",
                    Description = "Могущественная чародейка и возлюбленная Геральта.",
                    Gender = "Женский",
                    Race = "Человек",
                    Affiliation = "Чародейки",
                    IsPlayable = false
                },
                new Character
                {
                    ImageUrl = "/images/ciri.png",
                    Name = "Цири",
                    Title = "Дитя Старшей Крови",
                    Description = "Приёмная дочь Геральта, обладающая необычными способностями.",
                    Gender = "Женский",
                    Race = "Человек",
                    Affiliation = "Школа Волка",
                    IsPlayable = true
                },
                new Character
                {
                    ImageUrl = "/images/triss.png",
                    Name = "Трисс Меригольд",
                    Title = "Чародейка",
                    Description = "Чародейка, подруга Геральта и Йеннифэр.",
                    Gender = "Женский",
                    Race = "Человек",
                    Affiliation = "Чародейки",
                    IsPlayable = false
                }
            );
        }

        // Добавляем категории
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category
                {
                    Name = "Стальное оружие",
                    Description = "Оружие для сражения с людьми и обычными противниками."
                },
                new Category
                {
                    Name = "Серебряное оружие",
                    Description = "Оружие для охоты на чудовищ."
                },
                new Category
                {
                    Name = "Доспехи",
                    Description = "Защитное снаряжение ведьмака."
                }
            );
        }

        // Код обновления изображений персонажей находится здесь.

        // Обновляем данные Геральта
        var geralt = await context.Characters
            .FirstOrDefaultAsync(c => c.Name == "Геральт из Ривии");

        if (geralt != null)
        {
            geralt.ImageUrl = "/images/geralt.png";
            geralt.Race = "Человек";
            geralt.Affiliation = "Школа Волка";
            geralt.Biography =
                "Геральт из Ривии — знаменитый ведьмак Школы Волка. " +
                "С детства проходил суровую подготовку и мутации, которые сделали его " +
                "профессиональным охотником на чудовищ. Известен своими боевыми навыками, " +
                "владением мечами и нейтральным отношением к политическим конфликтам. " +
                "Его судьба тесно связана с Йеннифэр и Цири.";
        }

        // Обновляем данные Йеннифэр
        var yennefer = await context.Characters
            .FirstOrDefaultAsync(c => c.Name == "Йеннифэр из Венгерберга");

        if (yennefer != null)
        {
            yennefer.ImageUrl = "/images/yennefer.png";
            yennefer.Race = "Человек";
            yennefer.Affiliation = "Чародейки";
            yennefer.Biography =
                "Йеннифэр из Венгерберга — могущественная чародейка " +
                "с необыкновенным магическим талантом. Она обладает сильным характером, " +
                "независимостью и огромными знаниями в области магии. Йеннифэр является " +
                "одной из самых важных людей в жизни Геральта и играет ключевую роль " +
                "в судьбе Цири.";
        }

        // Обновляем данные Цири
        var ciri = await context.Characters
            .FirstOrDefaultAsync(c => c.Name == "Цири");

        if (ciri != null)
        {
            ciri.ImageUrl = "/images/ciri.png";
            ciri.Race = "Человек";
            ciri.Affiliation = "Школа Волка";
            ciri.Biography =
                "Цирилла Фиона Элен Рианнон, известная как Цири, — наследница " +
                "Старшей Крови и приёмная дочь Геральта и Йеннифэр. Она обладает " +
                "уникальными способностями, позволяющими перемещаться между мирами. " +
                "Цири обучалась боевым искусствам у ведьмаков Каэр Морхена и стала " +
                "одной из центральных фигур событий The Witcher 3: Wild Hunt.";
        }

        // Обновляем данные Трисс
        var triss = await context.Characters
            .FirstOrDefaultAsync(c => c.Name == "Трисс Меригольд");

        if (triss != null)
        {
            triss.ImageUrl = "/images/triss.png";
            triss.Race = "Человек";
            triss.Affiliation = "Чародейки";
            triss.Biography =
                "Трисс Меригольд — талантливая чародейка и специалист " +
                "по магии. Она известна добротой, состраданием и преданностью друзьям. " +
                "Трисс участвовала в важных политических событиях Северных Королевств " +
                "и помогала магам, преследуемым охотниками на колдунов. Она является " +
                "близкой подругой Геральта и Йеннифэр.";
        }
        // Добавляем Лютика
        var dandelion = await context.Characters
            .FirstOrDefaultAsync(c => c.Name == "Лютик");

        if (dandelion == null)
        {
            context.Characters.Add(new Character
            {
                ImageUrl = "/images/dandelion.png",
                Name = "Лютик",
                Title = "Знаменитый бард",
                Description = "Поэт, музыкант и близкий друг Геральта из Ривии.",
                Gender = "Мужской",
                Race = "Человек",
                Affiliation = "Бродячие артисты",
                IsPlayable = false,
                Biography =
                    "Лютик — известный бард, поэт и музыкант, настоящее имя которого " +
                    "Юлиан Альфред Панкрац, виконт де Леттенхоф. Он путешествует по " +
                    "Северным Королевствам, выступает перед публикой и сочиняет песни. " +
                    "Лютик является близким другом Геральта из Ривии и часто сопровождает " +
                    "его в приключениях. Несмотря на склонность попадать в неприятности, " +
                    "он обладает находчивостью, обаянием и преданностью своим друзьям."
            });
        }
        // Обновляем изображение уже существующего Лютика
        if (dandelion != null)
        {
            dandelion.ImageUrl = "/images/dandelion.png";
        }

        // Добавляем оружие
        if (!await context.Weapons.AnyAsync())
        {
            context.Weapons.AddRange(
                new Weapon
                {
                    Name = "Серебряный меч",
                    Description = "Меч для уничтожения чудовищ.",
                    WeaponType = "Серебряное",
                    Damage = 100,
                    RequiredLevel = 10,
                    Rarity = "Обычное",
                    Weight = 2.5f
                },
                new Weapon
                {
                    Name = "Стальной меч",
                    Description = "Меч для сражения с людьми и обычными противниками.",
                    WeaponType = "Стальное",
                    Damage = 100,
                    RequiredLevel = 5,
                    Rarity = "Обычное",
                    Weight = 2.0f
                },
                new Weapon
                {
                    Name = "Серебряный меч школы Волка",
                    Description = "Серебряный меч ведьмаков школы Волка.",
                    WeaponType = "Серебряное",
                    Damage = 150,
                    RequiredLevel = 20,
                    Rarity = "Редкое",
                    Weight = 2.8f
                },
                new Weapon
                {
                    Name = "Стальной меч школы Волка",
                    Description = "Стальной меч ведьмаков школы Волка.",
                    WeaponType = "Стальное",
                    Damage = 130,
                    RequiredLevel = 15,
                    Rarity = "Редкое",
                    Weight = 2.3f
                }
            );
        }

        // Добавляем монстров
        if (!await context.Monsters.AnyAsync())
        {
            context.Monsters.AddRange(
                new Monster
                {
                    Name = "Гуль",
                    Description = "Плотоядное чудовище, питающееся мертвецами.",
                    Category = "Некрофаг",
                    RecommendedLevel = 3,
                    Habitat = "Кладбища и поля сражений",
                    DangerLevel = "Низкий",
                    Loot = "Мутаген, части тела"
                },
                new Monster
                {
                    Name = "Полуденница",
                    Description = "Призрак, появляющийся в дневное время.",
                    Category = "Призрак",
                    RecommendedLevel = 10,
                    Habitat = "Поля и деревни",
                    DangerLevel = "Средний",
                    Loot = "Эссенция призрака"
                },
                new Monster
                {
                    Name = "Грифон",
                    Description = "Опасное крылатое чудовище.",
                    Category = "Реликт",
                    RecommendedLevel = 15,
                    Habitat = "Горы и открытые пространства",
                    DangerLevel = "Высокий",
                    Loot = "Перья, мутаген"
                },
                new Monster
                {
                    Name = "Водная баба",
                    Description = "Опасное чудовище, обитающее возле водоёмов.",
                    Category = "Некрофаг",
                    RecommendedLevel = 10,
                    Habitat = "Болота и водоёмы",
                    DangerLevel = "Средний",
                    Loot = "Мутаген, части тела"
                }
            );
        }
        await context.SaveChangesAsync();


        
    }
}
