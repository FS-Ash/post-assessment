<!--
  Write Vitest tests for this component: adding and removing an entry updates
  both totals; changing an entry's hours updates them; switching an entry
  between billable and non-billable moves its hours in or out of the billable
  total; an empty timesheet shows 0.0 for both.
-->
<script setup>
import { ref, computed } from 'vue'

const entries = ref([])

const totalHours = computed(() =>
  entries.value.reduce((sum, entry) => sum + entry.hours, 0)
)

const billableHours = computed(() =>
  entries.value
    .filter((entry) => entry.billable)
    .reduce((sum, entry) => sum + entry.hours, 0)
)

function addEntry(entry) {
  entries.value.push(entry)
}

function removeEntry(index) {
  entries.value.splice(index, 1)
}

function updateHours(index, hours) {
  entries.value[index].hours = hours
}

function setBillable(index, billable) {
  entries.value[index].billable = billable
}

defineExpose({ entries, totalHours, billableHours, addEntry, removeEntry, updateHours, setBillable })
</script>

<template>
  <div class="timesheet-total">
    <p class="total">Total: {{ totalHours.toFixed(1) }} h</p>
    <p class="billable">Billable: {{ billableHours.toFixed(1) }} h</p>
  </div>
</template>
