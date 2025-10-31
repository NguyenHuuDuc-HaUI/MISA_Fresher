<template>
  <div class="main-action d-flex justify-content-between align-items-center">
    <div class="left-action">
      <div class="searchSalary d-flex align-items-center">
        <i class="icon icon-search"></i>
        <MsInput id="searchSalary" :placeholder="searchPlaceholder" class="search-header" />
      </div>
    </div>
    <div class="right-action d-flex align-items-center">
      <Select
        v-if="showActiveSelect"
        v-model="selectedActive"
        :options="activesOptions"
        optionLabel="name"
        class="custom-select-right"
        style="width: 200px; height: 36px; align-items: center; border: none"
      />
      <Select
        v-if="showOrganizationSelect"
        v-model="selectedOrganizations"
        :options="organizationsOptions"
        optionLabel="name"
        class="custom-select-right"
        style="width: 280px; height: 36px; align-items: center"
      />
      <MsButton id="btnFilter" class="btn-white" @click="$emit('filter')"
        ><i class="icon icon-filter"></i
      ></MsButton>
      <MsButton id="btnSetting" class="btn-white" @click="$emit('settings')"
        ><i class="icon icon-setting"></i
      ></MsButton>
    </div>
  </div>
</template>
<script setup>
import MsInput from '@/components/bases/ms-input/MsInput.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import { ref, watch, computed } from 'vue'

const props = defineProps({
  showActiveSelect: { type: Boolean, default: true },
  showOrganizationSelect: { type: Boolean, default: true },
  activesOptions: {
    type: Array,
    default: () => [
      { name: 'Tất cả trạng thái', code: 'ALL' },
      { name: 'Đang theo dõi', code: 'ACTIVE' },
      { name: 'Ngừng theo dõi', code: 'INACTIVE' },
    ],
  },
  organizationsOptions: {
    type: Array,
    default: () => [
      { name: 'Tất cả đơn vị', code: 'ALL' },
      { name: 'Đơn vị A', code: 'A' },
      { name: 'Đơn vị B', code: 'B' },
    ],
  },
  searchPlaceholder: { type: String, default: 'Tìm kiếm' },
})

const emit = defineEmits(['filter', 'settings', 'change-active'])

const selectedActive = ref(props.activesOptions[0] || null)
const selectedOrganizations = ref(props.organizationsOptions[0] || null)

watch(
  () => props.activesOptions,
  (opts) => {
    if (!selectedActive.value && Array.isArray(opts) && opts.length) {
      selectedActive.value = opts[0]
    }
  },
  { deep: true },
)
// Emit when active status selection changes
watch(
  () => selectedActive.value,
  (val) => {
    const code = val?.code ?? 'ALL'
    emit('change-active', code)
  },
  { immediate: true },
)
watch(
  () => props.organizationsOptions,
  (opts) => {
    if (!selectedOrganizations.value && Array.isArray(opts) && opts.length) {
      selectedOrganizations.value = opts[0]
    }
  },
  { deep: true },
)
</script>
<style scoped>
.main-action {
  padding: 12px 20px;
  background-color: #ffffff;
}
.searchSalary {
  position: relative;
}
.searchSalary .icon-search {
  position: absolute;
  pointer-events: none;
  margin-left: 8px;
  opacity: 0.7;
}
.searchSalary .search-header {
  padding-left: 32px;
  width: 300px;
  height: 34px;
  background-color: #ffffff;
}
.right-action {
  gap: 16px;
}

/* Align option label left and checkmark icon to the right in PrimeVue Select/Dropdown */
:deep(.p-select-panel .p-select-option),
:deep(.p-dropdown-panel .p-dropdown-item) {
  display: flex;
  align-items: center;
  justify-content: space-between; /* label left, icon right */
}

/* Push any check icon to the far right */
:deep(.p-select-panel .p-select-option .p-icon),
:deep(.p-select-panel .p-select-option .p-select-option-icon),
:deep(.p-dropdown-panel .p-dropdown-item .p-icon),
:deep(.p-dropdown-panel .p-dropdown-item .p-dropdown-check-icon) {
  margin-left: auto;
}

/* Ensure label takes remaining space and truncates nicely */
:deep(.p-select-panel .p-select-option > span),
:deep(.p-dropdown-panel .p-dropdown-item > span) {
  flex: 1 1 auto;
  min-width: 0;
}
</style>
