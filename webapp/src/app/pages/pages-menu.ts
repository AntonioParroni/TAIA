import { NbMenuItem } from '@nebular/theme';

export const MENU_ITEMS: NbMenuItem[] = [
  {
    title: 'Dashboard',
    icon: 'home-outline',
    link: '/pages/dashboard',
  },
  {
    title: 'Timesheets',
    icon: 'file-outline',
    link: '/pages/tables/timesheets-table',
  },
  {
    title: 'Invoices',
    icon: 'credit-card-outline',
    link: '/pages/tables/invoice-table',
  },
  {
    title: 'Time Reports',
    icon: 'upload-outline',
    link: '/pages/tables/timereports-table',
  },
  {
    title: 'Reported hours',
    icon: 'clock-outline',
    link: '/pages/tables/reported-hours-table',
  },
  {
    title: 'Data',
    icon: 'grid-outline',
    children: [
      {
        title: 'Projects',
        link: '/pages/tables/project-table',
      },
      {
        title: 'Customers',
        link: '/pages/tables/customers-table',
      },
      {
        title: 'Customer rate cards',
        link: '/pages/tables/customer-rate-cards-table',
      },
      {
        title: 'People',
        link: '/pages/tables/people-table',
      },
      {
        title: 'Positions',
        link: '/pages/tables/positions-table',
      },
    ],
  },
];
