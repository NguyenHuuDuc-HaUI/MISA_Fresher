<template>
  <div class="main-action d-flex justify-content-between align-items-center">
    <div class="left-action d-flex align-items-center">
      <div class="searchSalary d-flex align-items-center">
        <i class="icon icon-search"></i>
        <MsInput
          id="searchSalary"
          v-model="searchText"
          :placeholder="searchPlaceholder"
          class="search-header"
        />
      </div>
      <Select
        v-if="inlineActiveSelect && showActiveSelect"
        v-model="selectedActive"
        :options="activesOptions"
        optionLabel="name"
        class="custom-select-right active-select"
        
      >
        <template #option="{ option }">
          <span>{{ option.name }}</span>
          <i
            v-if="showActiveTick && selectedActive && option?.code === selectedActive?.code"
            class="icon icon-tick"
            style="color:#34b057"
          ></i>
        </template>
      </Select>
    </div>
    <div class="right-action d-flex align-items-center" v-if="!inlineActiveSelect || showOrganizationSelect || showFilterButtons">
      <Select
        v-if="!inlineActiveSelect && showActiveSelect"
        v-model="selectedActive"
        :options="activesOptions"
        optionLabel="name"
        class="custom-select-right active-select"
        
      >
        <template #option="{ option }">
          <span>{{ option.name }}</span>
          <i
            v-if="showActiveTick && selectedActive && option?.code === selectedActive?.code"
            class="icon icon-tick"
            style="color:#34b057; margin-left: 20px;"
          ></i>
        </template>
      </Select>
      <MsTree
        v-if="showOrganizationSelect"
        inline
        :data-source="organizationData"
        key-expr="organizationId"
        display-expr="organizationName"
        :items-expr="'items'"
        selection-mode="single"
      />
      <template v-if="showFilterButtons">
        <MsButton id="btnFilter" class="btn-white" @click="$emit('filter')"
          ><i class="icon icon-filter"></i
        ></MsButton>
        <MsButton id="btnSetting" class="btn-white" @click="$emit('settings')"
          ><i class="icon icon-setting"></i
        ></MsButton>
      </template>
    </div>
  </div>
</template>
<script setup>
import MsInput from '@/components/bases/ms-input/MsInput.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import MsTree from '@/components/bases/ms-tree/MsTree.vue'
import { ref, watch, computed } from 'vue'

const props = defineProps({
  showActiveSelect: { type: Boolean, default: true },
  showOrganizationSelect: { type: Boolean, default: true },
  showFilterButtons: { type: Boolean, default: true },
  inlineActiveSelect: { type: Boolean, default: false },
  // Control showing the tick icon in the active Select's option template
  showActiveTick: { type: Boolean, default: true },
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

const emit = defineEmits(['filter', 'settings', 'change-active', 'search'])

const selectedActive = ref(props.activesOptions[0] || null)
const searchText = ref('')
// Cung cấp null để MsTree tự tìm nạp dữ liệu của chính nó (chế độ dự phòng)
const organizationData = ref(null)
// emit sự kiện khi tùy chọn trạng thái hoạt động thay đổi 
watch(
  () => props.activesOptions,
  (opts) => {
    if (!selectedActive.value && Array.isArray(opts) && opts.length) {
      selectedActive.value = opts[0]
    }
  },
  { deep: true },
)
// emit sự kiện khi trạng thái hoạt động được thay đổi
watch(
  () => selectedActive.value,
  (val) => {
    const code = val?.code ?? 'ALL'
    emit('change-active', code)
  },
  { immediate: true },
)

// emit sự kiện khi nội dung tìm kiếm thay đổi
watch(
  () => searchText.value,
  (val) => {
    emit('search', (val ?? '').toString())
  },
  { immediate: true },
)
</script>
<style scoped>
.main-action {
  padding: 12px 20px;
  background-color: #ffffff;
  display: flex;
  flex-direction: row;
  align-items: center;
  flex-wrap: nowrap;            /* keep everything on one line */
  overflow-x: auto;             /* scroll horizontally if overflow */
  -webkit-overflow-scrolling: touch;
  gap: 10px;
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
  width: clamp(220px, 40vw, 300px); /* responsive search width */
  height: 34px;
  background-color: #ffffff;
}
.right-action {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  flex-wrap: nowrap;
  flex: 0 0 auto;
  white-space: nowrap;
}
.gap-12 { gap: 12px; }

.left-action {
  display: inline-flex;
  align-items: center;
  gap: 12px;
  flex-wrap: nowrap;
  flex: 0 0 auto;
  white-space: nowrap;
}

.custom-select-right {
  width: 180px;
}

:deep(.custom-select-right) {
  min-height: 36px;
}
:deep(.p-select),
:deep(.p-dropdown) {
  min-height: 36px;
}

:deep(.p-select-panel .p-select-option),
:deep(.p-dropdown-panel .p-dropdown-item) {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
/* PrimeVue 3/4 uses data-pc-section attributes; add resilient selectors */
:deep(.p-select-panel [data-pc-section="option"]) {
  display: flex;
  align-items: center;
  justify-content: space-between !important;
  width: 100%; /* ensure full row width so space-between pushes icon to the far right */
}
:deep(.p-dropdown-panel [data-pc-section="item"]) {
  display: flex;
  align-items: center;
  justify-content: space-between !important;
  width: 100%;
}

:deep(.p-select-panel .p-select-option .p-icon),
:deep(.p-select-panel .p-select-option .p-select-option-icon),
:deep(.p-dropdown-panel .p-dropdown-item .p-icon),
:deep(.p-dropdown-panel .p-dropdown-item .p-dropdown-check-icon) {
  margin-left: auto;
}

:deep(.p-select-panel .p-select-option > span),
:deep(.p-dropdown-panel .p-dropdown-item > span) {
  flex: 1 1 auto;
  min-width: 0;
}

/* Also cover attribute-based structure to push tick icon to the far right */
:deep(.p-select-panel [data-pc-section="option"] .icon-tick),
:deep(.p-dropdown-panel [data-pc-section="item"] .icon-tick) {
  flex: 0 0 auto;
  display: inline-block;
}

:deep(.custom-select-right),
:deep(.active-select),
:deep(.org-select) {
  height: 36px;
}
:deep(.p-select.custom-select-right),
:deep(.p-dropdown.custom-select-right),
:deep(.p-select.active-select),
:deep(.p-dropdown.active-select),
:deep(.p-select.org-select),
:deep(.p-dropdown.org-select) {
  height: 36px;
  align-items: center;
}
:deep(.p-select .p-select-label),
:deep(.p-dropdown .p-dropdown-label) {
  line-height: 34px;
  font-size: 14px;
}

:deep(.active-select) {
  border: none !important;
  box-shadow: none !important;
}
:deep(.active-select:hover),
:deep(.active-select.p-focus),
:deep(.active-select.p-inputwrapper-focus),
:deep(.active-select:focus) {
  border: none !important;
  box-shadow: none !important;
}

@media (max-width: 1200px) {
  .custom-select-right { width: 200px; }
  .searchSalary .search-header { width: clamp(160px, 24vw, 200px); }
}

@media (max-width: 992px) {
  .searchSalary { flex: 0 0 auto; }
  .searchSalary .search-header { width: clamp(180px, 38vw, 280px); }
  .custom-select-right { width: clamp(140px, 26vw, 200px); }
}

@media (max-width: 576px) {
  .main-action { padding: 10px 12px; gap: 8px; }
  .gap-12 { gap: 8px; }
  .right-action { gap: 10px; }
  .searchSalary .search-header { width: clamp(160px, 42vw, 240px); }
  .custom-select-right { width: clamp(120px, 28vw, 180px); }
}
</style>
