import { createRouter, createWebHistory } from 'vue-router'
import SalaryComposition from '@/views/salary-composition/SalaryComposition.vue'
import MainSalary from '@/views/salary-composition/MainSalary.vue'
import EditSalary from '@/views/salary-composition/EditSalary.vue'
import SystemSalary from '@/views/salary-composition/SystemSalary.vue'
import ViewSalary from '@/views/salary-composition/ViewSalary.vue'
const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/salary-composition',
    },
    {
      path: '/salary-composition',
      component: SalaryComposition,
      children: [
        {
          path: '',
          name: 'MainSalary',
          component: MainSalary,
        },
        {
          path: 'new',
          name: 'EditSalary',
          component: EditSalary,
        },
        {
          path: 'system',
          name: 'SystemSalary',
          component: SystemSalary,
        },
        {
          path: 'view/:id',
          name: 'ViewSalary',
          component: ViewSalary,
          props: true,
        },
      ],
    },
  ],
})

export default router
