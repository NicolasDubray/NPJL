import { Calendar } from 'fullcalendar'
import classicThemePlugin from 'fullcalendar/themes/classic'
import multiMonthPlugin from 'fullcalendar/multimonth'
import dayGridPlugin from 'fullcalendar/daygrid'
import timeGridPlugin from 'fullcalendar/timegrid'
import interactionPlugin from 'fullcalendar/interaction'

import 'fullcalendar/skeleton.css'
import 'fullcalendar/themes/classic/theme.css'
import 'fullcalendar/themes/classic/palette.css'

let _dotNetObjRef;
let calendar;
let selectedDates = new Set();
let datesWithEvents = new Set();

export function initializeCalendar(calendarElem, dotNetObjRef) {
    _dotNetObjRef = dotNetObjRef;
    calendar = new Calendar(calendarElem, {
        plugins: [
            classicThemePlugin,
            multiMonthPlugin,
            dayGridPlugin,
            timeGridPlugin,
            interactionPlugin
        ],
        timeZone: 'Europe/Stockholm',
        initialView: 'dayGridMonth',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'multiMonthYear,dayGridMonth,timeGridWeek,timeGridDay'
        },
        select: function (info) {
            if (info.allDay) {
                // TODO: Remove logging or have it for a debug build config only.
                //console.log("Range start: ", info.startStr);
                //console.log("Range end: ", info.endStr)

                let curDate = new Date(info.startStr + 'T00:00:00Z');
                const endDate = new Date(info.endStr + 'T00:00:00Z');
                do {
                    const curDateISOString = curDate.toISOString().slice(0, 10);

                    if (selectedDates.has(curDateISOString)) {
                        selectedDates.delete(curDateISOString);
                    }
                    else {
                        selectedDates.add(curDateISOString);
                    }

                    curDate.setUTCDate(curDate.getUTCDate() + 1);
                }
                while (curDate.getTime() < endDate.getTime())

                calendar.unselect();

                _dotNetObjRef.invokeMethodAsync('DatesSelected', [...selectedDates]);

                // TODO: Remove logging or have it for a debug build config only.
                //console.log([...selectedDates]);
            }
        },
        eventDrop: function (info) {
            let movedEvents = [];

            console.log("eventDrop: function (info) called");

            const event =
            {
                id: Number(info.event.id),
                title: info.event.title,
                start: info.event.start.toISOString(),
                end: info.event.end.toISOString()
            }

            movedEvents.push(event);

            console.log("movedEvents.push(event) called");

            // TODO: Handle this datesWithCache rebuild via a function used here and in the other place.
            datesWithEvents.clear();
            for (const event of calendar.getEvents()) {
                const dateStart = new Date(event.start);
                const dateEnd = new Date(event.end);
                let curDate = new Date(dateStart);
                curDate.setHours(0, 0, 0, 0);

                while (curDate < dateEnd) {
                    datesWithEvents.add(curDate.toDateString());
                    curDate.setDate(curDate.getDate() + 1);
                }
            }

            console.log("datesWithEvents updated");

            console.log("EventsMoved payload:", movedEvents);
            console.table(movedEvents);
            console.log("First event JSON:", JSON.stringify(movedEvents[0], null, 2));

            _dotNetObjRef.invokeMethodAsync('EventsMoved', movedEvents);

            // const curDate = new Date(info.event.startStr + 'T00:00:00Z');
            // const newDate = new Date(info.event.startStr + 'T00:00:00Z');

            // let curDate = new Date(info.event.startStr + 'T00:00:00Z');
            // const endDate = new Date(info.event.endStr + 'T00:00:00Z');

            // if (selectedDates.has(curDateISOString)) {
            //     selectedDates.delete(curDateISOString);
            // }
            // else {
            //     selectedDates.add(curDateISOString);
            //
        },
        dayCellClass: function (info) {
            let isSelected = false;
            const dateInCalendarFormat = calendar.formatIso(info.date, true);
            if (selectedDates.has(dateInCalendarFormat))
                isSelected = true;

            let hasEvent = datesWithEvents.has(info.date.toDateString());

            if (isSelected && hasEvent)
                return 'selected-day set-day'
            else if (isSelected) 
                return 'selected-day';
            else if (hasEvent)
                return 'set-day';

            return '';
        },

        selectable: true,
        editable: true,
        ////eventStartEditable: false,
        //eventDurationEditable: true
        /*
        events: [
            { title: 'Meeting', start: new Date() }
        ]
        */
    })

    calendar.render()
}

export function updateCalendarEvents(events) {
    if (calendar) {
        calendar.removeAllEvents();
        const fullCalendarEvents = events.map(event => ({
            id: event.id,
            title: event.title,
            start: event.start,
            end: event.end,
            extendedProps: {
                source: event.source
            }
        }));
        calendar.addEventSource(fullCalendarEvents);

        datesWithEvents.clear();

        for (const event of events) {
            const dateStart = new Date(event.start);
            const dateEnd = new Date(event.end);
            let curDate = new Date(dateStart);
            curDate.setHours(0, 0, 0, 0);

            while (curDate < dateEnd) {
                datesWithEvents.add(curDate.toDateString());
                curDate.setDate(curDate.getDate() + 1);
            }
        }
    }
}

// export function updateCalendarEvents(events) {
//     if (calendar) {
//         calendar.removeAllEvents();

//         calendar.addEventSource(events);

//         const dateStart = new Date(event.start);
//         const dateEnd = new Date(event.end);
//         let curDate = new Date(dateStart);
//         curDate.setHours(0, 0, 0, 0);

//         while (curDate < dateEnd) {
//             datesWithEvents.add(curDate.toDateString());
//             curDate.setDate(curDate.getDate() + 1);
//         }
//     }
// }

export function destroyCalendar() {
    if (calendar) {
        calendar.destroy()
        calendar = undefined
    }
}
