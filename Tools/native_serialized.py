"""Correct recursive type-tree writer for Unity serialized-file version 9."""

class LegacyType:
    def __init__(self, obj):
        self.class_id = obj.type_id
        self.node = obj._get_typetree_node()

    def write(self, serialized_file, writer, is_ref):
        assert serialized_file.header.version == 9 and not is_ref
        writer.write_int(self.class_id)
        for index, node in enumerate(self.node.traverse()):
            writer.write_string_to_null(node.m_Type)
            writer.write_string_to_null(node.m_Name)
            writer.write_int(node.m_ByteSize)
            writer.write_int(index if node.m_Index is None else node.m_Index)
            # TPK stores array-ness in the node type; old native files require
            # the explicit flag too, even though UnityPy can parse without it.
            writer.write_int((1 if node.m_Type in ('Array', 'TypelessData') else 0)
                             if node.m_TypeFlags is None else node.m_TypeFlags)
            writer.write_int(node.m_Version)
            writer.write_int(node.m_MetaFlag or 0)
            writer.write_int(len(node.m_Children))

