using UnityEngine;

[System.Serializable]
public class MonumentData
{
    public string id, title, location, period, description, architecture, significance, facts;
    public Color accentColor;

    public MonumentData(string id, string title, string location, string period,
        string description, string architecture, string significance, string facts, Color accentColor)
    {
        this.id = id; this.title = title; this.location = location; this.period = period;
        this.description = description; this.architecture = architecture;
        this.significance = significance; this.facts = facts; this.accentColor = accentColor;
    }
}

public static class MonumentCatalog
{
    public static MonumentData[] All()
    {
        return new MonumentData[]
        {
            new MonumentData("india-gate", "India Gate", "New Delhi, India", "Completed in 1931",
                "India Gate is a monumental war memorial designed by Sir Edwin Lutyens. It commemorates Indian soldiers who died in the First World War and the Third Anglo-Afghan War.",
                "A large triumphal arch built primarily from sandstone, with restrained classical detailing and a broad ceremonial avenue.",
                "A major national memorial and landmark in the heart of New Delhi, set within the ceremonial landscape of Kartavya Path.",
                "Designed by Sir Edwin Lutyens • Opened in 1931 • The arch is about 42 metres high",
                new Color(0.78f, 0.48f, 0.27f)),
            new MonumentData("gateway-india", "Gateway of India", "Mumbai, Maharashtra", "Completed in 1924",
                "The Gateway of India is a monumental waterfront arch built to commemorate the 1911 visit of King George V and Queen Mary to Bombay.",
                "Its Indo-Saracenic design combines a monumental arch with details inspired by Gujarati and Islamic architecture. It was built using yellow basalt and reinforced concrete.",
                "Standing at Apollo Bunder beside the Arabian Sea, it became one of Mumbai's best-known public landmarks.",
                "Designed by George Wittet • Foundation stone laid in 1913 • Completed in 1924",
                new Color(0.77f, 0.62f, 0.39f)),
            new MonumentData("taj", "Taj Mahal", "Agra, Uttar Pradesh", "Construction began in 1632",
                "The Taj Mahal is a white-marble mausoleum commissioned by Mughal emperor Shah Jahan in memory of Mumtaz Mahal. Its garden, symmetry, calligraphy and inlaid stonework make it a landmark of Mughal architecture.",
                "A symmetrical complex with a central onion dome, four minarets, a reflecting pool, charbagh garden layout, marble inlay and calligraphic decoration.",
                "A UNESCO World Heritage Site and internationally recognised masterpiece of Mughal architecture.",
                "Commissioned by Shah Jahan • Located beside the Yamuna River • UNESCO inscription in 1983",
                new Color(0.73f, 0.82f, 0.87f)),
            new MonumentData("charminar", "Charminar", "Hyderabad, Telangana", "Built in 1591",
                "Charminar is a historic monument and mosque in Hyderabad, recognised for its four grand arches and four minarets. It stands in the city's historic centre near Laad Bazaar.",
                "A square structure with four monumental arches opening onto streets, with minarets rising at the corners and decorative stucco details.",
                "An enduring symbol of Hyderabad's history and urban identity, surrounded by a lively historic market district.",
                "Commissioned by Muhammad Quli Qutb Shah • Four minarets give it its name • Located in Hyderabad's old city",
                new Color(0.72f, 0.66f, 0.54f)),
            new MonumentData("qutub", "Qutb Minar", "Mehrauli, Delhi, India", "Construction began in the late 12th century",
                "Qutb Minar is a tapering minaret in the Qutb complex. Built primarily from red sandstone and marble, it is decorated with bands of inscriptions and fluting.",
                "A tall, tapering tower with projecting balconies, alternating angular and rounded fluting, and carved inscriptions.",
                "A UNESCO World Heritage Site that illustrates the early development of Indo-Islamic architecture in northern India.",
                "Construction began under Qutb-ud-din Aibak • The complex includes the Iron Pillar • UNESCO inscription in 1993",
                new Color(0.69f, 0.34f, 0.23f))
        };
    }
}
