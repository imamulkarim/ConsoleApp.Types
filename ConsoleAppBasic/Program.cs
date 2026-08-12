namespace ConsoleAppBasic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CalculateRoomRequired(3);
        }

        const int _event_duration = 1;
        int maximum_room = 24;
        private static void CalculateRoomRequired(int numberOfEvent)
        {
            string[] eventsStr = { "09:00", "10:00", "09:30" };

            //string[] eventsStr = { "09:00", "10:00", "12:30", "13:00", "15:00" };
            
            //string[] eventsStr = { "09:00", "09:15", "09:30", "09:00" };


            TimeSpan[] events = eventsStr.Select(t => TimeSpan.Parse(t)).OrderBy(s => s).ToArray();

            Dictionary<string, List<TimeSpan>> room_ = new Dictionary<string, List<TimeSpan>>();

            foreach (var item in events)
            {
                int room = 1;
                while (true)
                {
                    if (!room_.ContainsKey("room" + room))
                    {
                        room_.Add("room" + room, new List<TimeSpan> { item });
                        break;
                    }
                    else
                    {
                        var lastEvents = room_["room" + room];
                        // overlap need to allocate new room
                        if (lastEvents.Where(t => item >= t && item < t.Add(TimeSpan.FromHours(_event_duration))).Any())
                        {
                            room++;
                            if (!room_.ContainsKey("room" + room))
                            {
                                room_.Add("room" + room, new List<TimeSpan> { item });
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                        else
                        // no overlap, add to the existing room
                        {
                            room_.TryGetValue("room" + room, out List<TimeSpan> lastEvent);
                            lastEvent!.Add(item);
                            break;
                        }
                    }
                }

            }

            foreach (var room in room_)
            {
                Console.WriteLine($"{room.Key} : {string.Join(", ", room.Value.Select(t => t.ToString(@"hh\:mm")))}");
            }

        }

    }
}
