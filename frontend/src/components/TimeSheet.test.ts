import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import TimeSheet from './TimeSheet.vue'

describe('TimeSheetTotal', () => {
  it('add entry updates totals', () => {
    const wrapper = mount(TimeSheet)

    wrapper.vm.addEntry({ date: '2024-06-01', hours: 8 })
    expect(wrapper.vm.totalHours).toBe(8)
    expect(wrapper.vm.billableHours).toBe(0)    
  })

  it('remove entry updates totals', () => {
    const wrapper = mount(TimeSheet)
    wrapper.vm.addEntry({ date: '2024-06-01', hours: 8 })
    wrapper.vm.removeEntry(0)
    expect(wrapper.vm.totalHours).toBe(0)
    expect(wrapper.vm.billableHours).toBe(0)    
  })

  it('switch entry as billable updates totals', () => {
    const wrapper = mount(TimeSheet)
    wrapper.vm.addEntry({ date: '2024-06-01', hours: 8 })
    wrapper.vm.setBillable(0,true)
    expect(wrapper.vm.totalHours).toBe(8)
    expect(wrapper.vm.billableHours).toBe(8)    
  })

  it('switch entry as non-billable updates totals', () => {
    const wrapper = mount(TimeSheet)
    wrapper.vm.addEntry({ date: '2024-06-01', hours: 8 })
    wrapper.vm.setBillable(0,true)
    wrapper.vm.setBillable(0,false)
    expect(wrapper.vm.totalHours).toBe(8)
    expect(wrapper.vm.billableHours).toBe(0)    
  })

  it('empty timesheet has zero totals', () => {
    const wrapper = mount(TimeSheet)
    expect(wrapper.vm.totalHours).toBe(0)
    expect(wrapper.vm.billableHours).toBe(0)    
  })

}
)