using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Core.Services;

public class SubscriptionFilter
{
    public bool Matches(EventGridEvent evt, Subscription subscription)
    {
        // If subscription has event type filters, check if the event type matches
        if (subscription.EventTypeFilters != null && subscription.EventTypeFilters.Any())
        {
            return subscription.EventTypeFilters.Contains(evt.EventType);
        }

        // If no filters, match all events
        return true;
    }
}
