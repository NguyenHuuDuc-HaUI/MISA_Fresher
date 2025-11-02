<template>
  <DxDropDownBox
    class="ms-tree"
    v-model:value="treeBoxValue"
    :show-clear-button="true"
    :data-source="flatList"
    :value-expr="keyExpr"
    :display-expr="displayExpr"
    placeholder="Tất cả đơn vị"
  >
    <template #value>
      <span v-if="selectedNames.length">{{ selectedNames.join(', ') }}</span>
      <span v-else class="placeholder">Tất cả đơn vị</span>
    </template>
    <template #content>
      <DxTreeView
        ref="treeViewRef"
        :data-source="treeData"
        :key-expr="keyExpr"
        :display-expr="displayExpr"
        :items-expr="itemsExpr"
        :selection-mode="'multiple'"
        show-check-boxes-mode="normal"
        :select-nodes-recursive="true"
        :select-by-click="true"
        expand-all-enabled
        @content-ready="treeViewContentReady"
        @item-selection-changed="treeViewItemSelectionChanged"
      />
    </template>
  </DxDropDownBox>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import DxDropDownBox from 'devextreme-vue/drop-down-box'
import DxTreeView, { type DxTreeViewTypes } from 'devextreme-vue/tree-view'
import apiTree from '@/assets/js/apis/apiTree.js'

const props = defineProps({
  dataSource: { type: Array as any, default: null },
  keyExpr: { type: String, default: 'organizationId' },
  displayExpr: { type: String, default: 'organizationName' },
  itemsExpr: { type: String, default: 'items' },
  selectionMode: { type: String as any, default: 'multiple' },
  inline: { type: Boolean, default: false },
})

const treeBoxValue = ref<string[]>([]) // chứa danh sách ID đã chọn (đa lựa chọn)
const organizationData = ref<any[]>([]) // dữ liệu dạng cây
const flatOrganizationList = ref<any[]>([]) // danh sách phẳng
const treeViewRef = ref()
const isSyncing = ref(false)

const treeData = computed<any[]>(() =>
  props.dataSource ? (props.dataSource as any[]) : organizationData.value,
)
const flatList = computed<any[]>(() => flattenTree(treeData.value, [], props.itemsExpr))

// 🔹 Gọi API (đúng với class TreeAPI bạn đã tạo)
async function loadOrganizationTree() {
  try {
    // Gọi API qua lớp TreeAPI
    const res = await apiTree.getAll()
    const data = res?.data || []

    organizationData.value = data
    flatOrganizationList.value = flattenTree(data)
  } catch (error) {
    console.error('❌ Lỗi khi tải dữ liệu OrganizationTrees:', error)
  }
}

// Đệ quy để flatten toàn bộ node
function flattenTree(
  nodes: any[],
  result: any[] = [],
  itemsKey: string = 'items',
  parentId: string | null = null,
) {
  for (const node of nodes) {
    const id = node[props.keyExpr]
    const name = node[props.displayExpr]
    result.push({
      [props.keyExpr]: id,
      [props.displayExpr]: name,
      parentId,
    })
    const children = node[itemsKey]
    if (children && children.length) {
      flattenTree(children, result, itemsKey, id)
    }
  }
  return result
}

onMounted(() => {
  if (!props.dataSource) {
    loadOrganizationTree()
  } else {
    flatOrganizationList.value = flattenTree(treeData.value, [], props.itemsExpr)
  }
})

// Đồng bộ TreeView khi mở dropdown
function treeViewContentReady() {
  syncTreeViewSelection()
}

// Đồng bộ trạng thái chọn
function syncTreeViewSelection() {
  const treeView = treeViewRef.value?.instance
  if (!treeView) return
  if (isSyncing.value) return
  isSyncing.value = true
  try {
    treeView.unselectAll()
    treeBoxValue.value?.forEach((val: string) => {
      treeView.selectItem(val)
    })
  } finally {
    isSyncing.value = false
  }
}

// Khi tick/untick checkbox
function treeViewItemSelectionChanged(e: DxTreeViewTypes.ItemSelectionChangedEvent) {
  if (isSyncing.value) return
  const treeView = e.component
  const node: any = (e as any).node
  if (node) {
    // Chọn/bỏ chọn toàn bộ con theo trạng thái node cha
    toggleChildrenSelection(treeView, node, node.selected)
  }
  // Cập nhật danh sách khóa đã chọn
  const keys = treeView.getSelectedNodeKeys()
  treeBoxValue.value = keys
}

// Đệ quy chọn/bỏ chọn các node con
function toggleChildrenSelection(treeView: any, node: any, selected: boolean) {
  if (!node || !node.children || !node.children.length) return
  isSyncing.value = true
  try {
    node.children.forEach((child: any) => {
      if (selected) treeView.selectItem(child.key)
      else treeView.unselectItem(child.key)
      // Tiếp tục đệ quy cho các cấp con nhỏ hơn
      toggleChildrenSelection(treeView, child, selected)
    })
  } finally {
    isSyncing.value = false
  }
}

// Hàm kiểm tra node có con không
function hasChildren(id: string) {
  return flatOrganizationList.value.some((item) => item.parentId === id)
}

// Chỉ hiển thị các node cha (node có con)
const selectedNames = computed(() => {
  const ids = Array.isArray(treeBoxValue.value) ? (treeBoxValue.value as string[]) : []
  return flatList.value
    .filter((item: any) => ids.includes(item[props.keyExpr]) && hasChildren(item[props.keyExpr]))
    .map((item: any) => item[props.displayExpr])
})
</script>

<style scoped>
.placeholder {
  color: #9E9E9E;
}
.ms-tree {
  width: 350px;
}

/* Làm cho chiều rộng phản hồi – thu nhỏ trên các cửa sổ xem nhỏ hơn*/
@media (max-width: 1200px) {
  :deep(.ms-tree-dd) { width: clamp(260px, 28vw, 340px); }
}
@media (max-width: 992px) {
  :deep(.ms-tree-dd) { width: clamp(220px, 26vw, 320px); }
}
@media (max-width: 576px) {
  :deep(.ms-tree-dd) { width: clamp(180px, 48vw, 280px); }
}


:deep(.ms-tree-dd .dx-dropdowneditor-input-wrapper),
:deep(.ms-tree-dd .dx-texteditor-input-container) {
  min-height: 34px;
  height: 34px;
}
:deep(.ms-tree-dd .dx-texteditor-input) {
  height: 34px;
  line-height: 34px;
  padding-top: 0;
  padding-bottom: 0;
}
:deep(.ms-tree-dd .dx-dropdowneditor-button) {
  height: 34px;
}
/* Set chiều cao cho các phần tử bên trong */
:deep(.dx-dropdowneditor-input-wrapper),
:deep(.dx-texteditor-input-container) {
  min-height: 36px;
}

/* ẩn icon */
/* :deep(.dx-treeview-toggle-item-visibility) {
  display: none !important;
}
:deep(.dx-treeview-toggle-item-visibility::after) {
  content: "\f0da"; 
  font-family: "Font Awesome 6 Free";
  font-weight: 900;
  font-size: 14px;
  color: #007bff;
  margin-left: 4px;
  transition: transform 0.2s ease;
}

:deep(.dx-treeview-item-expanded > .dx-treeview-toggle-item-visibility::after) {
  transform: rotate(90deg);
} */

/* Customize DevExtreme TreeView checkboxes to green background and white tick */
:deep(.dx-treeview .dx-checkbox .dx-checkbox-icon) {
  border-color: #d1d5db; /* light gray by default */
}

:deep(.dx-checkbox .dx-checkbox-icon) {
  background-color: #fff; /* unchecked bg */
  border-color: #d1d5db; /* unchecked border */
  background-image: none !important;
}
/* Checked state: green bg + border, white tick */
:deep(.dx-checkbox-checked .dx-checkbox-icon) {
  background-color: #34b057;
  border-color: #34b057 !important;
  color: #fff !important;
  font: 16px / 1 DXIcons !important;
}
/* Indeterminate state (parent partially selected): keep checkbox white with no colored bar */
:deep(.dx-checkbox-indeterminate .dx-checkbox-icon) {
  background-color: #fff;
  border-color: #d1d5db;
}
:deep(.dx-checkbox-indeterminate .dx-checkbox-icon::before) {
  background-color: transparent !important;
  border-color: transparent !important;
}

:deep(.dx-checkbox-container .dx-checkbox-icon) {
  width: 16px !important;
  height: 16px !important;
  border: 1px solid #666666;
}
/* White tick for checked */
:deep(.dx-treeview .dx-checkbox-checked .dx-checkbox-icon::before) {
  border-color: #fff; /* DevExtreme draws the tick via borders */
}
/* White bar for indeterminate state */
:deep(.dx-treeview .dx-checkbox-indeterminate .dx-checkbox-icon::before) {
  background-color: #fff;
}

/* Replace expand/collapse arrows with plus/minus square icons */
/* Hide any default arrow content */
:deep(.dx-treeview .dx-treeview-toggle-item-visibility::before) {
  content: none !important;
}
/* In case DevExtreme uses icon font element inside toggler */
:deep(.dx-treeview .dx-treeview-toggle-item-visibility .dx-icon) {
  display: none !important;
}
/* Base toggler size and mask config */
:deep(.dx-treeview .dx-treeview-toggle-item-visibility) {
  width: 16px;
  height: 16px;
  display: inline-block;
  background: currentColor; /* color can be inherited */
  -webkit-mask-image: url('@/components/icons/Icon.svg');
  mask-image: url('@/components/icons/Icon.svg');
  -webkit-mask-repeat: no-repeat;
  mask-repeat: no-repeat;
  /* Collapsed state => plus square */
  -webkit-mask-position: -122px -42px; /* .icon-plus-square */
  mask-position: -122px -42px;
}
/* Opened (expanded) state => minus square */
:deep(.dx-treeview .dx-treeview-toggle-item-visibility-opened) {
  -webkit-mask-position: -102px -42px; /* .icon-minus-square */
  mask-position: -102px -42px;
}
</style>
