<template>
  <DxDropDownBox
    class="ms-tree"
    v-model:value="treeBoxValue"
    :show-clear-button="true"
    :data-source="flatList"
    :value-expr="keyExpr"
    :display-expr="displayExpr"
    placeholder="Tất cả đơn vị"
    field-template="field"
  >
    <template #field="{ value }">
      <span v-if="selectedNames.length === 0" class="placeholder">Tất cả đơn vị</span>
      <div class="custom-item">
        <DxTextBox :value="value" :read-only="true" />
        <div style="display: flex">
          <div class="custom-item-label" v-for="a in selectedNames">{{ a }}</div>
        </div>
      </div>
    </template>
    <!-- <template #value>
      <span v-if="selectedNames.length">{{ selectedNames.join(', ') }}</span>
      <span v-else class="placeholder">Tất cả đơn vị</span>
    </template> -->
    <template #content>
      <!-- Search above level-1 nodes -->
      <div class="ms-tree-search">
        <i class="icon icon-search"></i>
        <MsInput
          v-model="searchText"
          class="ms-tree-search-input"
          placeholder="Tìm kiếm"
        />
      </div>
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
        :search-enabled="true"
        :search-mode="'contains'"
        :search-expr="displayExpr"
        :search-value="searchText"
        expand-all-enabled
        @content-ready="treeViewContentReady"
        @item-selection-changed="treeViewItemSelectionChanged"
      >
      </DxTreeView>
    </template>
  </DxDropDownBox>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import DxDropDownBox from 'devextreme-vue/drop-down-box'
import DxTreeView, { type DxTreeViewTypes } from 'devextreme-vue/tree-view'
import DxTextBox from 'devextreme-vue/text-box'
import MsInput from '@/components/bases/ms-input/MsInput.vue'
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
const didFirstExpand = ref(false)
const searchText = ref('')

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
  // On the first time the TreeView content is ready, expand all level-1 parents
  expandRootNodesOnce()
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

// Expand level-1 nodes (parents with parentId === null) only once on first open
function expandRootNodesOnce() {
  if (didFirstExpand.value) return
  const treeView = treeViewRef.value?.instance
  if (!treeView) return
  const idKey = props.keyExpr as string
  try {
    const roots = (flatList.value || [])
      .filter((n: any) => n.parentId == null)
      .map((n: any) => n[idKey])
    roots.forEach((id: any) => treeView.expandItem(id))
    didFirstExpand.value = true
  } catch (err) {
    // noop: if any issue, avoid blocking user interaction
    didFirstExpand.value = true
  }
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

// Hiển thị: nếu chọn tất cả con của một cha -> hiển thị tên cha; nếu chỉ chọn một phần con -> hiển thị tên các node con đó.
// Nếu chọn trực tiếp cha (do chọn cha sẽ chọn hết con) -> hiển thị tên cha.
const selectedNames = computed(() => {
  const idKey = props.keyExpr as string
  const nameKey = props.displayExpr as string
  // Normalize selected ids to strings for consistent comparison
  const ids = new Set<string>(
    Array.isArray(treeBoxValue.value)
      ? (treeBoxValue.value as any[]).map((x) => String(x))
      : [],
  )
  if (!flatList.value?.length || ids.size === 0) return []

  // Build lookup maps with normalized id strings
  type NodeInfo = { id: string; name: string; parentId: string | null }
  const byId = new Map<string, NodeInfo>()
  const childrenByParent = new Map<string | null, string[]>()
  for (const raw of flatList.value as any[]) {
    const idStr = String(raw[idKey])
    const parentIdStr = raw.parentId == null ? null : String(raw.parentId)
    const nameStr = String(raw[nameKey] ?? '')
    byId.set(idStr, { id: idStr, name: nameStr, parentId: parentIdStr })
    if (!childrenByParent.has(parentIdStr)) childrenByParent.set(parentIdStr, [])
    childrenByParent.get(parentIdStr)!.push(idStr)
  }

  // Determine parents to display: parent selected OR all direct children selected
  const parentsToDisplay = new Set<string>()
  childrenByParent.forEach((childIds, parentId) => {
    if (parentId == null) return
    if (!childIds || childIds.length === 0) return
    const parentSelected = ids.has(parentId)
    const allChildrenSelected = childIds.every((cid) => ids.has(cid))
    if (parentSelected || allChildrenSelected) parentsToDisplay.add(parentId)
  })

  // Collapse to top-most parents only: if a parent in parentsToDisplay has an ancestor also in the set, drop it
  function hasAncestorInSet(nodeId: string, set: Set<string>): boolean {
    let cur = byId.get(nodeId)
    while (cur && cur.parentId != null) {
      if (set.has(cur.parentId)) return true
      cur = byId.get(cur.parentId)
    }
    return false
  }
  const effectiveParents = new Set<string>()
  parentsToDisplay.forEach((pid) => {
    if (!hasAncestorInSet(pid, parentsToDisplay)) effectiveParents.add(pid)
  })

  // If an effective parent is selected, suppress all of its descendants from display
  function isCoveredByDisplayedParent(nodeId: string): boolean {
    let cur = byId.get(nodeId)
    while (cur && cur.parentId != null) {
      if (effectiveParents.has(cur.parentId)) return true
      cur = byId.get(cur.parentId)
    }
    return false
  }

  // Collect display IDs
  const displayIds = new Set<string>()
  // Always include selected top-most parents
  effectiveParents.forEach((pid) => displayIds.add(pid))
  // Include selected nodes not covered by a displayed parent
  ids.forEach((sid) => {
    if (!isCoveredByDisplayedParent(sid) && !displayIds.has(sid)) displayIds.add(sid)
  })

  // Names in tree order
  const result: string[] = []
  for (const raw of flatList.value as any[]) {
    const idStr = String(raw[idKey])
    if (displayIds.has(idStr)) result.push(String(raw[nameKey] ?? ''))
  }
  return result
})
</script>

<style>
.dx-treeview-toggle-item-visibility {
  mask-image: url('@/components/icons/Icon.svg');
  mask-repeat: no-repeat;
  background-color: currentColor;
  mask-position: -122px -42px;
  width: 16px;
  height: 16px;
}
.dx-treeview-toggle-item-visibility.dx-treeview-toggle-item-visibility-opened {
  mask-position: -102px -42px;
  width: 16px;
  height: 16px;
}
.dx-dropdowneditor-icon {
  mask-image: url('@/components/icons/Icon.svg');
  mask-repeat: no-repeat;
  background-color: currentColor;
  mask-position: -105px -7px;
  width: 10px !important;
  height: 6px !important;
}

.dx-texteditor-input-container {
  display: none !important;
}
</style>

<style scoped>
.placeholder {
  color: #9e9e9e;
  padding: 8px;
}
.ms-tree {
  width: 350px;
}

/* Search bar above the tree */
.ms-tree-search {
  position: relative;
  padding: 6px 8px 4px 8px;
  border-bottom: 1px solid #eee;
}
.ms-tree-search .icon-search {
  position: absolute;
  left: 12px;
  top: 50%;
  transform: translateY(-50%);
  opacity: 0.6;
  pointer-events: none;
}
.ms-tree-search-input {
  width: 100%;
}
:deep(.ms-tree-search-input input) {
  height: 28px;
  line-height: 28px;
  padding-left: 40px; /* make room for the search icon inside the input */
  box-sizing: border-box;
}
/* Also support PrimeVue input class if MsInput wraps it */
:deep(.ms-tree-search-input .p-inputtext) {
  padding-left: 40px;
  box-sizing: border-box;
}
/* Hover/focus: PrimeVue input border green */
:deep(.ms-tree-search-input .p-inputtext:hover),
:deep(.ms-tree-search-input .p-inputtext:focus),
:deep(.ms-tree-search-input input:hover),
:deep(.ms-tree-search-input input:focus) {
  border-color: #34b057 !important;
}
/* Hide built-in DevExtreme TreeView search editor; we use our MsInput instead */
:deep(.dx-treeview-search) {
  display: none !important;
}

.custom-item-label{
  margin: 8px;
  padding-right: 32px;
  border-radius: 4px;
}

/* Làm cho chiều rộng phản hồi – thu nhỏ trên các cửa sổ xem nhỏ hơn*/
@media (max-width: 1200px) {
  :deep(.ms-tree-dd) {
    width: clamp(260px, 28vw, 340px);
  }
}
@media (max-width: 992px) {
  :deep(.ms-tree-dd) {
    width: clamp(220px, 26vw, 320px);
  }
}
@media (max-width: 576px) {
  :deep(.ms-tree-dd) {
    width: clamp(180px, 48vw, 280px);
  }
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
/* Hover: checkbox border green */
:deep(.dx-checkbox.dx-state-hover .dx-checkbox-icon),
:deep(.dx-treeview .dx-checkbox.dx-state-hover .dx-checkbox-icon),
:deep(.dx-treeview .dx-checkbox:hover .dx-checkbox-icon) {
  border-color: #34b057 !important;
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
